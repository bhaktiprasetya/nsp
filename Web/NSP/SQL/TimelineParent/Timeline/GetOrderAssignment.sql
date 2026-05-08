DECLARE 
@@SUP_CD varchar(max) 
,@@SUPP_PLAN varchar(max)

set @@SUP_CD = CASE WHEN LEN(@SUP) > 4 THEN LEFT(@SUP,4) else @SUP END
set @@SUPP_PLAN =CASE WHEN LEN(@SUP) > 4 THEN RIGHT(@SUP,1) else  null END

SELECT 1 FROM (
select
  ROW_NUMBER() over(order by (select 1)) seq_no
, roa.TL_TYPE 
, roa.RTEGRPCD
, try_convert(int, roa.RUNSEQ) runseq
, roa.RTEDATE
, roa.RCVCOMPDOCKCD
, roa.SUPPCD
, roa.SUPPPLANTCD
, roa.SUPPDOCKCD
, roa.DHNDSTRTIME2
, roa.DHNDENDTIME2
, roa.UNLOADSTRDATE
, roa.UNLOADSTRTIME
, roa.UNLOADENDDATE
, roa.UNLOADENDTIME
, roa.DORDDATE
, try_convert(datetime, roa.ORDDATE) ORDDATE
, roa.ORDSEQ
, roa.PLANE
from TB_R_ORDER_ASSIGNMENT roa
JOIN (
   SELECT
      @@SUP_CD SUP_CD 
    , @@SUPP_PLAN SUPP_PLAN
    , @RTE RTE
    , @DFR DFR
    , @DTO DTO
    ) P ON 1=1 
join (select distinct try_convert(bigint, value) id from string_split(@IDLIST, ',') v ) v 
   on (ISNULL(@IDLIST, '') = '' or v.id = roa.oa_id )
WHERE 
		(
			ISNULL(@@SUP_CD, '') = ''
			OR (
				roa.SUPPCD = @@SUP_CD 
				) 
			AND (
				ISNULL(@@SUPP_PLAN, '') = ''
					OR (
						roa.SUPPPLANTCD = @@SUPP_PLAN
					)
			)
		)
		AND (
		ISNULL(@RTE, '') = ''
		OR roa.RTEGRPCD LIKE '%' + @RTE + '%'
		)
		AND (ISNULL(@TL_TYPE,'') = '' OR roa.TL_TYPE  = @TL_TYPE)
 and ((P.DFR IS NULL AND P.DTO IS NULL) OR  (CAST(roa.UNLOADSTRDATE AS DATE) >= CAST(P.DFR AS DATE) AND CAST(roa.UNLOADSTRDATE AS DATE) <=  CAST(P.DTO AS DATE) AND CAST(roa.UNLOADENDDATE AS DATE) >= CAST(P.DFR AS DATE) AND CAST(roa.UNLOADENDDATE AS DATE) <= CAST(P.DTO AS DATE)))
 ORDER BY roa.rtedate
) A 