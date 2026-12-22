-- Security Center also uses TB_M_MENU to validate the referring page.
SET XACT_ABORT ON;
BEGIN TRANSACTION;
INSERT INTO dbo.TB_M_MENU (APP_ID, MENU_ID, MENU_PARENT, MENU_TEXT, MENU_TIPS, IS_ACTIVE,
    VISIBILITY, URL, GLYPH, CREATED_BY, CREATED_DT, CHANGED_BY, CHANGED_DT, SEPARATOR)
SELECT 'NSP', M.Id, M.ParentId, M.Title, M.Tips, 'Y', 'Y', M.Url, M.Glyph,
       'XD11', GETDATE(), 'XD11', GETDATE(), 2
FROM (VALUES
    ('CrossDock', 'menu', 'Cross Dock', 'Cross Dock', '#', 'cubes'),
    ('CrossDockTransaction', 'CrossDock', 'Transaction', 'Cross Dock Transaction', '#', 'cubes'),
    ('ChangeOrderNumber', 'CrossDockTransaction', 'Change Order Number', 'Change Order Number', 'ASN/ChangeOrderNumber', 'file')
) M(Id, ParentId, Title, Tips, Url, Glyph)
WHERE NOT EXISTS (SELECT 1 FROM dbo.TB_M_MENU WITH (UPDLOCK, HOLDLOCK)
                  WHERE APP_ID = 'NSP' AND MENU_ID = M.Id);
COMMIT TRANSACTION;
