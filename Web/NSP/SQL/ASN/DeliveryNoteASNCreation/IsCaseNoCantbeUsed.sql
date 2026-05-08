drop table if exists #_temp1

select distinct top 1 @CASE_NO AS CASE_NO into #_temp1 
from TB_R_CASE_LABEL_LAST_SEQ  A
    where 
    A.SUPPLIER_CD = Left (@CASE_NO, 4) and
    a.SUPPLIER_PLANT_CD = substring (@CASE_NO,5,1) and
    a.INITIAL_PALLETIZE = SUBSTRING (@CASE_NO,6,1) and
    A.CASE_LABEL_LAST_SEQ = Right (@CASE_NO,2)

drop table if exists #_temp2

select distinct top 1 @CASE_NO AS CASE_NO, A.ASN_LAST_SEQ into #_temp2 
        from TB_R_CASE_LABEL_LAST_SEQ A
        where
        A.SUPPLIER_CD = Left (@CASE_NO, 4) and
        a.SUPPLIER_PLANT_CD = substring (@CASE_NO,5,1) and
        a.INITIAL_PALLETIZE = SUBSTRING (@CASE_NO,6,1) and
        a.CASE_LABEL_LAST_SEQ = right (@CASE_NO,2)
        AND A.USED_FLAG = '1' and A.ASN_LAST_SEQ is not null

IF ((select count(1) from #_temp1) = 0) 
 begin
    select 'Case No = '+ @CASE_NO + ' seq is not exist' as result
    return;
 end

 IF EXISTS 
(
   select 1 from #_temp2
 ) 
 begin 
    select 'Case No = '+CASE_NO+' still in use in other ASN NO = '+ASN_LAST_SEQ as result from #_temp2
    return;
 end

 select '' as result