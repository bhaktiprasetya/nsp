
DECLARE @@Query VARCHAR(MAX)=''
,@@SYSTEM_TYPE VARCHAR(MAX)=''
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

SET @@REPORT_PAINTER_CAT = ISNULL(@REPORT_PAINTER_CAT,'') 
SET @@REPORT_PAINTER_SUB_CAT = ISNULL(@REPORT_PAINTER_SUB_CAT,'') 
SET @@REPORT_PAINTER_SYSTEM_ID = ISNULL(@REPORT_PAINTER_SYSTEM_ID,'') 
SET @@REPORT_PAINTER_ID = ISNULL(@REPORT_PAINTER_ID,'') 
SET @@REPORT_PAINTER_NM = ISNULL(@REPORT_PAINTER_NM,'') 


SET @@Query = '
select count(1) from TB_M_REPORT_PAINTER_H H WITH (NOLOCK)
WHERE 1=1 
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
'+@@Filter10


Exec (@@Query)

