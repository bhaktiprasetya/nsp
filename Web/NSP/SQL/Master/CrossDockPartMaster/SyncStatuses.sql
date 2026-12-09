-- TODO: the screen sample and the TB_M_SYSTEM reference rows disagree on Success/Failed codes.
-- Display the maintained system master value until the code mapping is confirmed.
SELECT SYSTEM_CD AS VALUE, SYSTEM_CD + ' - ' + SYSTEM_VALUE AS DESCRIPTION
FROM TB_M_SYSTEM
WHERE SYSTEM_TYPE = 'XDOCK_SYNC_STATUS'
ORDER BY SYSTEM_CD
