-- XD11 Change Order Number messages. IDs are included in the text by MessageRepository.
DECLARE @MESSAGES TABLE (MSG_ID VARCHAR(15), MSG_TYPE VARCHAR(3), MSG_TEXT VARCHAR(1000));
INSERT INTO @MESSAGES (MSG_ID, MSG_TYPE, MSG_TEXT) VALUES
('MNSPXD11001E','E','Please select at least 1 record data!'),
('MNSPXD11002E','E','data order not yet cancel'),
('MNSPXD11003E','E','Data Already Replacement with Order No {0} and Destination {1}'),
('MNSPXD11004E','E','No data found for change Order Number'),
('MNSPXD11005E','E','Data Already Use Replacement for Order No {0} and Destination {1}'),
('MNSPXD11006E','E','Cancellation quantity does not match the replacement quantity'),
('MNSPXD11007E','E','Replacement order {0} for destination {1} has already been used.'),
('MNSPXD11008E','E','Select orders with the same part number, supplier and plant.'),
('MNSPXD11009E','E','No Data Found'),
('MNSPXD11010E','E','Cannot identify a unique order line for order {0} and destination {1}.'),
('MNSPXD11011E','E','Enter both Created Date values. From must be on or before To.'),
('MNSPXD11012E','E','Request failed. Please try again.'),
('MNSPXD11013E','E','The request data is invalid. Please check the input and try again.');

DECLARE @SYSTEM TABLE (SYSTEM_TYPE VARCHAR(50), SYSTEM_CD VARCHAR(50), SYSTEM_VALUE VARCHAR(100));
INSERT INTO @SYSTEM (SYSTEM_TYPE, SYSTEM_CD, SYSTEM_VALUE) VALUES
('XD11_ORIGINAL_STATUS','2','Cancel'),
('XD11_ORIGINAL_STATUS','6','Receive'),
('XD11_REPLACEMENT_STATUS','Need','Need'),
('XD11_REPLACEMENT_STATUS','Already Replacement','Already Replacement'),
('XD11_REPLACEMENT_STATUS','No Need','No Need');

UPDATE S
SET S.SYSTEM_VALUE = C.SYSTEM_VALUE, S.CHANGED_BY = 'SYSTEM', S.CHANGED_DT = GETDATE()
FROM dbo.TB_M_SYSTEM S JOIN @SYSTEM C
  ON C.SYSTEM_TYPE = S.SYSTEM_TYPE AND C.SYSTEM_CD = S.SYSTEM_CD;

INSERT dbo.TB_M_SYSTEM (SYSTEM_TYPE, SYSTEM_CD, SYSTEM_VALUE, CREATED_BY, CREATED_DT)
SELECT C.SYSTEM_TYPE, C.SYSTEM_CD, C.SYSTEM_VALUE, 'SYSTEM', GETDATE()
FROM @SYSTEM C
WHERE NOT EXISTS (SELECT 1 FROM dbo.TB_M_SYSTEM S
                  WHERE S.SYSTEM_TYPE = C.SYSTEM_TYPE AND S.SYSTEM_CD = C.SYSTEM_CD);

UPDATE M
SET M.MSG_TYPE = S.MSG_TYPE,
    M.MSG_TEXT = S.MSG_TEXT,
    M.CHANGED_BY = 'SYSTEM',
    M.CHANGED_DT = GETDATE()
FROM dbo.TB_M_MESSAGE M
JOIN @MESSAGES S ON S.MSG_ID = M.MSG_ID;

INSERT dbo.TB_M_MESSAGE (MSG_ID, MSG_TYPE, MSG_TEXT, CREATED_BY, CREATED_DT)
SELECT S.MSG_ID, S.MSG_TYPE, S.MSG_TEXT, 'SYSTEM', GETDATE()
FROM @MESSAGES S
WHERE NOT EXISTS (SELECT 1 FROM dbo.TB_M_MESSAGE M WHERE M.MSG_ID = S.MSG_ID);
