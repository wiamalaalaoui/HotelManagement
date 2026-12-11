CREATE OR ALTER TRIGGER dbo.TR_AlertesReservations
ON dbo.Reservations
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Nouvelle réservation

    INSERT INTO dbo.Alertes
    (
        Titre,
        Message,
        Type,
        DateCreation,
        EstLue,
        IdReservation
    )
    SELECT
        N'Nouvelle réservation',
        CONCAT(
            N'Une nouvelle réservation a été enregistrée : ',
            i.Reference
        ),
        N'Réservation',
        GETDATE(),
        0,
        i.IdReservation

    FROM inserted i

    LEFT JOIN deleted d
        ON i.IdReservation = d.IdReservation

    WHERE d.IdReservation IS NULL;


    -- Réservation confirmée

    INSERT INTO dbo.Alertes
    (
        Titre,
        Message,
        Type,
        DateCreation,
        EstLue,
        IdReservation
    )
    SELECT
        N'Réservation confirmée',
        CONCAT(
            N'La réservation ',
            i.Reference,
            N' a été confirmée.'
        ),
        N'Confirmation',
        GETDATE(),
        0,
        i.IdReservation

    FROM inserted i

    INNER JOIN deleted d
        ON i.IdReservation = d.IdReservation

    WHERE i.Statut = N'Confirmée'
      AND d.Statut <> N'Confirmée';


    -- Réservation annulée

    INSERT INTO dbo.Alertes
    (
        Titre,
        Message,
        Type,
        DateCreation,
        EstLue,
        IdReservation
    )
    SELECT
        N'Réservation annulée',
        CONCAT(
            N'La réservation ',
            i.Reference,
            N' a été annulée.'
        ),
        N'Annulation',
        GETDATE(),
        0,
        i.IdReservation

    FROM inserted i

    INNER JOIN deleted d
        ON i.IdReservation = d.IdReservation

    WHERE i.Statut = N'Annulée'
      AND d.Statut <> N'Annulée';

END;
GO