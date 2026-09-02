
DECLARE @@Query VARCHAR(MAX)=''
,@@SYSTEM_TYPE VARCHAR(MAX)=''
,@@USER_ID VARCHAR(MAX)=''
,@@SYSTEM_CD VARCHAR(MAX)=''
,@@VALID_DT VARCHAR(MAX)
,@@Filter1  VARCHAR(MAX)=''
,@@Filter2  VARCHAR(MAX)=''
,@@Filter3  VARCHAR(MAX)=''
,@@Filter4  VARCHAR(MAX)=''
,@@Filter5  VARCHAR(MAX)=''
,@@Filter6  VARCHAR(MAX)=''
,@@Filter7  VARCHAR(MAX)=''
,@@Filter8  VARCHAR(MAX)=''
,@@Filter9  VARCHAR(MAX)=''
,@@Filter10  VARCHAR(MAX)=''
,@@REPORT_PAINTER_CAT VARCHAR(MAX)=''
,@@REPORT_PAINTER_SUB_CAT VARCHAR(MAX)='' 
,@@REPORT_PAINTER_LOGIN VARCHAR(MAX)=''
,@@REPORT_PAINTER_SYSTEM_ID VARCHAR(MAX)=''
,@@REPORT_PAINTER_ID VARCHAR(MAX)=''
,@@REPORT_PAINTER_NM VARCHAR(MAX)=''

--set default ordering if parameter order is null or blank

SET @@Filter1 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter1))
SET @@Filter2 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter2))
SET @@Filter3 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter3))
SET @@Filter4 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter4))
SET @@Filter5 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter5))
SET @@Filter6 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter6))
SET @@Filter7 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter7))
SET @@Filter8 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter8))
SET @@Filter9 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter9))
SET @@Filter10 = (SELECT [dbo].[Fn_Common_FilterParam] (@Filter10))

SET @@USER_ID = ISNULL(@USER_ID,'') 
SET @@REPORT_PAINTER_CAT = ISNULL(@REPORT_PAINTER_CAT,'') 
SET @@REPORT_PAINTER_SUB_CAT = ISNULL(@REPORT_PAINTER_SUB_CAT,'') 
SET @@REPORT_PAINTER_SYSTEM_ID = ISNULL(@REPORT_PAINTER_SYSTEM_ID,'') 
SET @@REPORT_PAINTER_ID = ISNULL(@REPORT_PAINTER_ID,'') 
SET @@REPORT_PAINTER_NM = ISNULL(@REPORT_PAINTER_NM,'') 

IF OBJECT_ID('tempdb..#Result') IS NOT NULL 
DROP TABLE #Result

IF OBJECT_ID('tempdb..#RETURNRESULT') IS NOT NULL 
DROP TABLE #RETURNRESULT

SET @@Query = 'DECLARE @@CNT BIGINT;
select row_number() over(order by [CHANGED_DT] desc) as seq_no,  * 
INTO #Result
from (
select
       H.REPORT_PAINTER_SYSTEM_ID
	  ,H.REPORT_PAINTER_ID
      ,H.REPORT_PAINTER_NM
      ,H.REPORT_PAINTER_SUB_CAT
      ,H.REPORT_PAINTER_CAT
      ,H.LIMIT_ROW
      ,ISNULL(H.LAST_DOWNLOAD_BY,'''') LAST_DOWNLOAD_BY
      ,H.LAST_DOWNLOAD_DT
      ,H.CREATED_BY
      ,H.CREATED_DT
      ,H.CHANGED_BY
      ,H.CHANGED_DT from TB_M_REPORT_PAINTER_H H WITH (NOLOCK)
WHERE 1=1 
AND H.CREATED_BY LIKE ''%'+@@USER_ID +'%'' 
AND H.REPORT_PAINTER_CAT LIKE ''%'+@@REPORT_PAINTER_CAT +'%'' 
AND H.REPORT_PAINTER_SYSTEM_ID LIKE ''%'+@@REPORT_PAINTER_SYSTEM_ID +'%'' 
AND H.REPORT_PAINTER_SUB_CAT LIKE ''%'+@@REPORT_PAINTER_SUB_CAT +'%'' 
AND H.REPORT_PAINTER_ID LIKE ''%'+@@REPORT_PAINTER_ID +'%'' 
AND H.REPORT_PAINTER_NM LIKE ''%'+@@REPORT_PAINTER_NM +'%'' 
'+@@Filter1+'
'+@@Filter2+'
'+@@Filter3+'
'+@@Filter4+'
'+@@Filter5+'
'+@@Filter6+'
'+@@Filter7+'
'+@@Filter8+'
'+@@Filter9+'
'+@@Filter10+'
UNION
select
       H.REPORT_PAINTER_SYSTEM_ID
	  ,H.REPORT_PAINTER_ID
      ,H.REPORT_PAINTER_NM
      ,H.REPORT_PAINTER_SUB_CAT
      ,H.REPORT_PAINTER_CAT
      ,H.LIMIT_ROW
      ,ISNULL(H.LAST_DOWNLOAD_BY,'''') LAST_DOWNLOAD_BY
      ,H.LAST_DOWNLOAD_DT
      ,H.CREATED_BY
      ,H.CREATED_DT
      ,H.CHANGED_BY
      ,H.CHANGED_DT from TB_M_REPORT_PAINTER_H H WITH (NOLOCK)
	  JOIN TB_M_REPORT_PAINTER_USER U ON H.REPORT_PAINTER_ID = U.REPORT_PAINTER_ID
WHERE 1=1 
AND U.USER_NM LIKE ''%'+@@USER_ID +'%'' 
AND H.REPORT_PAINTER_SYSTEM_ID LIKE ''%'+@@REPORT_PAINTER_SYSTEM_ID +'%''
AND H.REPORT_PAINTER_CAT LIKE ''%'+@@REPORT_PAINTER_CAT +'%'' 
AND H.REPORT_PAINTER_SUB_CAT LIKE ''%'+@@REPORT_PAINTER_SUB_CAT +'%'' 
AND H.REPORT_PAINTER_ID LIKE ''%'+@@REPORT_PAINTER_ID +'%'' 
AND H.REPORT_PAINTER_NM LIKE ''%'+@@REPORT_PAINTER_NM +'%'' 
'+@@Filter1+'
'+@@Filter2+'
'+@@Filter3+'
'+@@Filter4+'
'+@@Filter5+'
'+@@Filter6+'
'+@@Filter7+'
'+@@Filter8+'
'+@@Filter9+'
'+@@Filter10+'




) tb where 1=1'  
--seq_no between  '+CAST(@RowStart AS VARCHAR)+' and '+CAST(@RowEnd AS VARCHAR)

SET @@Query = @@Query + '
SELECT * 
INTO #RETURNRESULT
FROM #Result
SELECT @@CNT = COUNT(1) FROM #Result
SELECT *, @@CNT as CNT FROM #RETURNRESULT 
where SEQ_NO between '+CAST(@RowStart AS VARCHAR)+' and '+CAST(@RowEnd AS VARCHAR)+'
'

Exec (@@Query)
