SET IDENTITY_INSERT dbo.Chambres ON;

INSERT INTO dbo.Chambres
(IdChambre, Numero, Etage, Capacite, Description,
Statut, TypeChambre, PrixParNuit, ImageUrl)
VALUES
(1, '101', 1, 1, N'Chambre simple confortable',
N'Disponible', N'Simple', 350, '/images/simple.jpg'),

(2, '102', 1, 2, N'Chambre double élégante',
N'Disponible', N'Double', 500, '/images/double.jpg'),

(3, '201', 2, 4, N'Suite spacieuse et luxueuse',
N'Disponible', N'Suite', 900, '/images/suite.jpg');

SET IDENTITY_INSERT dbo.Chambres OFF;
SELECT * FROM dbo.Chambres;