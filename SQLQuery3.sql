USE [aspnet-Hotel.FrontOffice-f934305e-dfb0-4e96-b6e0-8d96cdae4685];

IF NOT EXISTS (SELECT 1 FROM dbo.Chambres)
BEGIN
    SET IDENTITY_INSERT dbo.Chambres ON;

    INSERT INTO dbo.Chambres
    (
        IdChambre,
        Numero,
        Etage,
        Capacite,
        Description,
        Statut,
        TypeChambre,
        PrixParNuit,
        ImageUrl,
        IdTypeChambre
    )
    VALUES
    (
        1, '101', 1, 1,
        N'Chambre individuelle confortable',
        N'Disponible', N'Simple',
        350, '/images/simple.jpg', 1
    ),
    (
        2, '102', 1, 2,
        N'Chambre confortable pour deux personnes',
        N'Disponible', N'Double',
        500, '/images/double.jpg', 2
    ),
    (
        3, '201', 2, 4,
        N'Suite spacieuse et luxueuse',
        N'Disponible', N'Suite',
        900, '/images/suite.jpg', 3
    );

    SET IDENTITY_INSERT dbo.Chambres OFF;
END;

UPDATE c
SET c.IdTypeChambre = t.IdTypeChambre
FROM dbo.Chambres c
INNER JOIN dbo.TypesChambres t
ON c.TypeChambre = t.Nom
WHERE c.IdTypeChambre IS NULL;

SELECT * FROM dbo.Chambres;