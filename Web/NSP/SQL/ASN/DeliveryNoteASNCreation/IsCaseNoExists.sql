DROP TABLE IF EXISTS ##check_selected_case_no
SELECT TOP 1 CASE_NO 
,CASE WHEN LEN(T.SUB_SUPP_CD) > 0 THEN T.SUB_SUPP_CD else T.SUPPLIER_CD end as supplier_cd
,CASE WHEN LEN(T.SUB_SUPP_PLANT) > 0 THEN T.SUB_SUPP_PLANT else T.SUPPLIER_PLANT end as supplier_plant  
INTO ##check_selected_case_no
FROM TB_T_ASN T 
LEFT JOIN TB_R_PRA_DAILY_ORDER_MANIFEST M ON M.MANIFEST_NO = T.MANIFEST_NO 
WHERE (M.SUPPLIER_CD  <> LEFT(@CASE_NO,4) OR M.SUPPLIER_PLANT <> SUBSTRING(@CASE_NO,5,1))
OR (M.SUB_SUPP_CD  <> LEFT(@CASE_NO,4) OR M.SUB_SUPP_PLANT <> SUBSTRING(@CASE_NO,5,1))

IF EXISTS (SELECT TOP 1 1 FROM ##check_selected_case_no
)
BEGIN
    SELECT TOP 1 'Wrong supplier code in Case No '+@CASE_NO+', supplier cd ' + supplier_cd +', supplier plant ' + supplier_plant as result
	from ##check_selected_case_no
END
ELSE
SELECT '' as result;