drop table if exists ##asn_check
select coalesce(CONVERT(varchar, a.DELIVERY_DT, 23),null) as DELIVERY_DT, ISNULL(ROUTE,'-') as ROUTE, ISNULL(RIT,'-') as RIT, ISNULL(SUPPLIER_CD,'-') as SUPPLIER_CD,
ISNULL(SUPPLIER_PLANT,'-') as SUPPLIER_PLANT, ISNULL(SUB_SUPP_CD,'-') as SUB_SUPP_CD, ISNULL(SUB_SUPP_PLANT,'-') as SUB_SUPP_PLANT 
,CASE WHEN(a.SUB_SUPP_CD IS NOT NULL) THEN a.SUB_SUPP_CD ELSE a.SUPPLIER_CD END as SUPP
into ##asn_check
from TB_T_ASN a
where a.REMAIN_QTY > 0
AND (ISNULL(@COMPANY_CD, '') = '')
OR a.CREATED_BY = @CREATED_BY
group by DELIVERY_DT, ROUTE, RIT, SUPPLIER_CD, SUPPLIER_PLANT, SUB_SUPP_CD, SUB_SUPP_PLANT

drop table if exists ##asn_count
select a.DELIVERY_DT,a.[ROUTE],a.RIT, a.SUPP 
into ##asn_count
from ##asn_check a
group by a.DELIVERY_DT, a.[ROUTE], a.RIT, SUPP

declare @@asn_count int = (select count(1) from ##asn_count)

select *, @@asn_count as ASN_COUNT
from ##asn_check