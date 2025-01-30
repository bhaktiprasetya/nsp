DELETE FROM TB_M_H0107_PICKING_OPERATION

INSERT INTO TB_M_H0107_PICKING_OPERATION 
(
 MAKER_CD										
,PART_NO											
,PART_NO_LENGTH											
,PART_NO_WIDTH											
,PART_NO_HEIGHT										
,PART_NO_VOL											
,PART_NO_WEIGHT																					
,CREATE_DT								
,CREATE_BY											
,UPDATE_DT											
,UPDATE_BY	
)
SELECT 
 MAKER_CD										
,PART_NO											
,PART_NO_LENGTH											
,PART_NO_WIDTH											
,PART_NO_HEIGHT										
,PART_NO_VOL											
,PART_NO_WEIGHT																					
,CREATE_DT								
,CREATE_BY											
,GETDATE()											
,'NSP_JOB'	
FROM #TEMP_TB_M_H0107_PICKING_OPERATION