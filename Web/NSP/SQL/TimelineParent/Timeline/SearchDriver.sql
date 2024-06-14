declare
 @@page INT = coalesce(try_convert(int, @page), 1)
,@@lim INT = COALESCE(TRY_CONVERT(INT, @RowsPerPage), 10)
,@@SUPP VARCHAR(15) = TRY_CONVERT(VARCHAR(15), NULLIF(@SUP,''))
,@@RTE VARCHAR(15) = TRY_CONVERT(VARCHAR(15), NULLIF(@RTE,''))
,@@DFR DATETIME = TRY_CONVERT(DATETIME, NULLIF(@DFR,''))
,@@DTO DATETIME = TRY_CONVERT(DATETIME, NULLIF(@DTO,''))
,@@seqfr INT,@@seqto INT,@@tot int
SELECT
    @@seqfr= ((@@page - 1) * @@lim)
  , @@seqto = @@page * @@lim
select @@tot = count(1) from tB_R_DRIVER_DATA d
JOIN (
   SELECT      
      @@SUPP SUPP
    , @@RTE RTE
    , @@DFR DFR
    , @@DTO DTO
    ) P ON 1=1
where ((p.dfr IS NULL AND p.dto IS NULL) OR  d.ARRVDATETIME BETWEEN p.dfr AND p.dto)
 AND (P.SUPP IS NULL OR D.LOGPTCD = P.SUPP)
 AND (P.RTE IS NULL OR D.RTEGRPCD = P.RTE)
select
  ROW_NUMBER() over(order by (select 1)) seq_no
, @@tot [RowsCount]
, d.TL_TYPE
, d.DATAID
, d.RTEGRPCD
, d.RUNSEQ
, d.RTEDATE
, d.LOGPTCD
, d.PLANTCD
, d.DOCKCD
, d.ARRVDATETIME
, d.DPTDATETIME
, d.LOGPARTNERCD
, CONVERT(VARCHAR(12), d.DD_ID) PK
from TB_R_DRIVER_DATA d
JOIN (
   SELECT      
      @@SUPP SUPP
    , @@RTE RTE
    , @@DFR DFR
    , @@DTO DTO
    ) P ON 1=1
where ((p.dfr IS NULL AND p.dto IS NULL) OR  d.ARRVDATETIME BETWEEN p.dfr AND p.dto)
 AND (P.SUPP IS NULL OR D.LOGPTCD = P.SUPP)
 AND (P.RTE IS NULL OR D.RTEGRPCD = P.RTE)
  ORDER BY d.rtedate
 OFFSET @@SEQFR ROWS
 FETCH NEXT @@lim ROWS ONLY