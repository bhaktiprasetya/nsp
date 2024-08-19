--SELECT '' as VALUE, '' as DESCRIPTION
--UNION
--SELECT SUPPLIER_CD + '-' + SUPPLIER_PLANT_CD as VALUE, SUPPLIER_CD + '-' + SUPPLIER_PLANT_CD as DESCRIPTION 
--FROM TB_M_SUPPLIER with (nolock)
--WHERE ISNULL(@SUPPLIER_CD, '') = '' OR SUPPLIER_CD = @SUPPLIER_CD;

Select '' as VALUE, '--All--' as DESCRIPTION 
UNION 
SELECT distinct CONCAT(SUPPLIER_CD,'-',SUPPLIER_PLANT_CD) as VALUE,
CONCAT(SUPPLIER_CD,'-',SUPPLIER_PLANT_CD) as DESCRIPTION
from
(select supplier_cd, supplier_plant_cd from TB_M_SUPPLIER
union all
select sub_supplier_cd as supplier_cd, sub_supplier_plant_cd as supplier_plant_cd from TB_M_SUPPLIER) tb
where supplier_cd is not null and supplier_plant_cd is not null and  supplier_cd like coalesce(concat(@SUPPLIER_CD,'%'),supplier_cd) order by VALUE