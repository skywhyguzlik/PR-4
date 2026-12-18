import os, json, subprocess, tempfile, time, urllib.request, urllib.error, pathlib, uuid, socket
root=pathlib.Path(__file__).resolve().parent
def call(path, body=None, token='', code=200):
    req=urllib.request.Request(f'http://127.0.0.1:{port}/'+path, None if body is None else json.dumps(body).encode(),
        {'Content-Type':'application/json','Authorization':'Bearer '+token})
    try: resp=urllib.request.urlopen(req,timeout=6)
    except urllib.error.HTTPError as error: resp=error
    with resp:
        raw=resp.read().decode()
        assert resp.status==code,(path,resp.status,raw[:200])
        return json.loads(raw) if raw and code==200 else raw
def test():
    creds=dict(login='test',password='example88',repeat='example88')
    call('auth/register',dict(creds,repeat='bad'),code=400)
    token=call('auth/register',creds)['token']
    call('auth/register',creds,code=409)
    call('auth/login',dict(creds,password='incorrect'),code=401)
    a=call('auth/login',dict(login='admin',password='testAdmin9'))['token']
    other=call('auth/register',dict(creds,login='other'))['token']
    def state(t=token):return call('state',token=t)
    def change(action,id=1,qty=0,text='',point=0,t=token,code=200):
        call('change/'+action,dict(id=id,qty=qty,text=text,point=point,active=True),t,code)
    assert len(state('')['products'])==6
    change('cart',qty=1,t='',code=401)
    change('category',text='Test',code=403)
    change('favorite')
    assert state()['favorites']==[1]
    change('move')
    assert not state()['favorites']
    change('cart',qty=31,code=400)
    change('cart',5,1,code=400)
    change('cart',qty=2)
    change('buy',0,30000,'Дом',code=400)
    change('buy',4,60000,'Дом',code=400)
    change('buy',2,72000,code=400)
    change('buy',2,72000,'Дом')
    assert state()['cart'][0]['qty']==2
    change('buy',0,30000,point=1)
    assert not state()['cart'] and not state(other)['orders']
    assert state()['products'][0]['stock']==28
    product=state()['products'][0]
    call('product',product,token,403)
    call('product',dict(product,price=9900,active=False),a)
    change('buy',1,9900,point=1,code=400)
    assert state()['orders'][0]['lines'][0]['price']==15000
    change('status',2,text='Отменён',t=a)
    change('status',2,text='Отменён',t=a,code=400)
    assert state()['products'][0]['stock']==30
    change('review',1,5,'Отлично')
    change('review',1,3,'Нормально',t=other)
    assert state('')['products'][0]['rating']==4
    change('review',1,4,'Хорошо')
    assert state('')['products'][0]['rating']==3.5
    change('moderate',1,t=a)
    assert state()['products'][0]['rating']==3
    change('category',0,text='Новые',t=a)
    change('point',0,text='Площадь',t=a)
    call('product',dict(product,id=0,name='Новый товар',category=3),a)
    assert len(state()['products'])==7 and len(state()['points'])==3
    # Two buyers race to purchase the final unit.
    from concurrent.futures import ThreadPoolExecutor
    call('product',dict(product,id=0,name='Последняя упаковка',stock=1),a)
    last=state()['products'][-1]
    def buy_one(who):
        payload=json.dumps(dict(id=last['id'],qty=last['price'],point=1)).encode()
        req=urllib.request.Request(f'http://127.0.0.1:{port}/change/buy',payload,
            {'Content-Type':'application/json','Authorization':'Bearer '+who})
        try:
            with urllib.request.urlopen(req,timeout=10) as result:return result.status
        except urllib.error.HTTPError as error:return error.code
    with ThreadPoolExecutor(2) as pool:
        assert sorted(pool.map(buy_one,[token,other]))==[200,400]
    assert state()['products'][-1]['stock']==0
    call('logout',{},token)
    change('cart',qty=1,code=401)

    assert state(other)['products'][0]['name']=='Красные яблоки'
    change('category',3,text='Сезонные',t=a)
    change('point',1,text='ул. Лесная, 9',t=a)
    assert 'Садовая' in next(o for o in state(a)['orders'] if o['id']==2)['destination']
    assert any(c['name']=='Сезонные' for c in state(other)['categories'])

server = os.environ.get('MARKET_TEST_SERVER', r'.\SQLEXPRESS')
database = 'PR4_Test_' + uuid.uuid4().hex
def sql(statement, catalog='master'):
    subprocess.run(['sqlcmd','-S',server,'-E','-C','-b','-d',catalog,'-Q',statement],check=True)
with socket.socket() as sock:
    sock.bind(('127.0.0.1',0))
    port = sock.getsockname()[1]
conn = f'Server={server};Database={database};Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
sql(f'CREATE DATABASE [{database}]')
try:
    with tempfile.TemporaryDirectory() as temp:
        proc=subprocess.Popen(['dotnet',str(root.parent/'bin/Debug/net9.0/Api_Nagieva.dll')],cwd=temp,
            env=dict(os.environ,MARKET_ADMIN='testAdmin9',MARKET_DB=conn,MarketPort=str(port)))
        try:
            for i in range(90):
                assert proc.poll() is None
                try:call('state');break
                except urllib.error.URLError:time.sleep(.2)
            test()
            sql("IF EXISTS(SELECT 1 FROM dbo.Users WHERE login='test' AND hash='example88') THROW 50001, 'Password stored in plain text', 1;",database)
            sql("DBCC CHECKCONSTRAINTS WITH ALL_CONSTRAINTS",database)
            print('OK')
        finally:
            proc.terminate();proc.wait()
finally:
    sql(f'DROP DATABASE [{database}]')
