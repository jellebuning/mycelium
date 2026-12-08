SET NOCOUNT ON;

-- The API creates the schema when it starts, so wait for it.
WHILE OBJECT_ID('dbo.Organisations') IS NULL WAITFOR DELAY '00:00:03';

IF NOT EXISTS (SELECT 1 FROM Organisations WHERE Hash = '$(ORGANISATION_HASH)')
    INSERT INTO Organisations (Hash) VALUES ('$(ORGANISATION_HASH)');
