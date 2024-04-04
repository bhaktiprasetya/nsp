
CREATE PROCEDURE [dbo].[sp_GenerateCaseLabel] @SUPPLIER_CD VARCHAR(6) = '0005-1'
	,@DOCK_CD VARCHAR(4) = '1L'
	,@QTY INT = '1'
	,@USER_ID VARCHAR(20) = 'Teguh'
AS
BEGIN
  SET FMTONLY OFF
  SET NOCOUNT ON;
 -- DROP TABLE IF EXISTS #TMP_PRINT;
	CREATE TABLE #TMP_PRINT (
		Title VARCHAR(50)
		,DockCd VARCHAR(4)
		,CaseNo VARCHAR(10)
		,PrintOn VARCHAR(20)
		,PrintBy VARCHAR(20)
		,PathBarcode VARCHAR(250)
		);

	Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A001'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);

		Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A002'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);
		
	Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A003'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);

	Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A004'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);
	Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A004'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);
	Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A004'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);
	Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A004'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);
	Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A004'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);
	Insert into #TMP_PRINT VALUES(
	'TMMIN - SP EXPORT'
	, 'SM'
	, '00051A004'
	, FORMAT(GETDATE(), 'dd/MM/yyyy HH:mm:ss')
	,@USER_ID
	,NULL
	);
	SELECT Title, DockCd, CaseNo, PrintOn, PrintBy, PathBarcode
	FROM #TMP_PRINT;

END