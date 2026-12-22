INSERT INTO TB_M_MENU
(
APP_ID
,MENU_ID
,MENU_PARENT
,MENU_TEXT
,MENU_TIPS
,IS_ACTIVE
,VISIBILITY
,URL
,GLYPH
,CREATED_BY
,CREATED_DT
,CHANGED_BY
,CHANGED_DT
,SEPARATOR
,TARGET
)
SELECT APP_ID
,'01submenu-YellowLineandCYStock' MENU_ID
,'InventoryTaking' MENU_PARENT
,'Yellow Line and CY Stock' MENU_TEXT
,'Yellow Line and CY Stock' MENU_TIPS
,IS_ACTIVE
,VISIBILITY
,'InventoryTaking/YellowLineandCYStock' URL
,'file' GLYPH
,'FID.Ridwan' CREATED_BY
,GETDATE() CREATED_DT
,'FID.Ridwan' CHANGED_BY
,GETDATE() CHANGED_DT
,SEPARATOR
,TARGET 
FROM TB_M_MENU WHERE APP_ID = 'NSP' AND MENU_ID = '01submenu-ForecastInquiry'
UNION ALL
SELECT APP_ID
,'01submenu-InTakPeriodMaintenance' MENU_ID
,'InventoryTaking' MENU_PARENT
,'Intak Period Maintenance' MENU_TEXT
,'Intak Period Maintenance' MENU_TIPS
,IS_ACTIVE
,VISIBILITY
,'InventoryTaking/InTakPeriodMaintenance' URL
,'file' GLYPH
,'FID.Ridwan' CREATED_BY
,GETDATE() CREATED_DT
,'FID.Ridwan' CHANGED_BY
,GETDATE() CHANGED_DT
,SEPARATOR
,TARGET 
FROM TB_M_MENU WHERE APP_ID = 'NSP' AND MENU_ID = '01submenu-ForecastInquiry'

IF NOT EXISTS
(
    SELECT 1
    FROM TB_M_MENU
    WHERE APP_ID = 'NSP'
      AND MENU_ID = 'ReportPainterRetrieval'
)
BEGIN
    INSERT INTO TB_M_MENU
    (
        APP_ID
        ,MENU_ID
        ,MENU_PARENT
        ,MENU_TEXT
        ,MENU_TIPS
        ,IS_ACTIVE
        ,VISIBILITY
        ,URL
        ,GLYPH
        ,CREATED_BY
        ,CREATED_DT
        ,CHANGED_BY
        ,CHANGED_DT
        ,SEPARATOR
        ,TARGET
    )
    VALUES
    (
        'NSP'
        ,'ReportPainterRetrieval'
        ,'Common'
        ,'Report Painter'
        ,'Report Painter'
        ,'Y'
        ,'Y'
        ,'Common/ReportPainterRetrieval'
        ,'file'
        ,'FID.Ridwan'
        ,'2026-05-20 17:03:45.040'
        ,'FID.Ridwan'
        ,'2026-05-20 17:03:45.040'
        ,2
        ,NULL
    );
END

IF NOT EXISTS
(
    SELECT 1
    FROM TB_M_MENU
    WHERE APP_ID = 'NSP'
      AND MENU_ID = 'ReportPainterMaintenance'
)
BEGIN
    INSERT INTO TB_M_MENU
    (
        APP_ID
        ,MENU_ID
        ,MENU_PARENT
        ,MENU_TEXT
        ,MENU_TIPS
        ,IS_ACTIVE
        ,VISIBILITY
        ,URL
        ,GLYPH
        ,CREATED_BY
        ,CREATED_DT
        ,CHANGED_BY
        ,CHANGED_DT
        ,SEPARATOR
        ,TARGET
    )
    VALUES
    (
        'NSP'
        ,'ReportPainterMaintenance'
        ,'Common'
        ,'Report Painter Maintenance'
        ,'Report Painter Maintenance'
        ,'Y'
        ,'Y'
        ,'Common/ReportPainterMaintenance'
        ,'file'
        ,'FID.Ridwan'
        ,'2026-05-20 17:03:45.040'
        ,'FID.Ridwan'
        ,'2026-05-20 17:03:45.040'
        ,2
        ,NULL
    );
END
