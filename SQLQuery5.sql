CREATE OR ALTER TRIGGER dbo.TR_AlertesPaiements
ON dbo.Paiements
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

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
        N'Nouveau paiement',

        CONCAT(
            N'Un paiement de ',
            CAST(i.Montant AS DECIMAL(18,2)),
            N' DH a été enregistré par ',
            i.ModePaiement,
            N'. Réservation : ',
            r.Reference
        ),

        N'Paiement',
        GETDATE(),
        0,
        i.IdReservation

    FROM inserted i

    INNER JOIN dbo.Reservations r
        ON i.IdReservation = r.IdReservation

    WHERE i.Statut = N'Validé';

END;
GO