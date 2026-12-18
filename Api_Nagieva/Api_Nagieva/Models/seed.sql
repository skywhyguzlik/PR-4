INSERT INTO dbo.Categories(name) VALUES(N'Фрукты'),(N'Наборы');
INSERT INTO dbo.Points(name,active) VALUES(N'ул. Садовая, 14',1),(N'пр. Мира, 35',1);
INSERT INTO dbo.Products(name,description,category,photo,price,stock,pack,active) VALUES
(N'Красные яблоки',N'Сочные яблоки для перекуса и выпечки.',1,N'apple.jpg',15000,30,3,1),
(N'Ананас',N'Спелый ананас с золотистой мякотью.',1,N'pineapple.jpg',72000,7,1,1),
(N'Бананы',N'Сладкие бананы для завтрака.',1,N'banana.jpg',12500,12,4,1),
(N'Апельсины для сока',N'Семейный набор сочных апельсинов.',2,N'orange.jpg',60000,10,12,1),
(N'Яблоки для шарлотки',N'Большая упаковка красных яблок.',2,N'apple.jpg',39000,0,9,1),
(N'Апельсин',N'Сладкий цитрус с тонкой кожурой.',1,N'orange.jpg',8500,20,1,1);
