USE [EA021_NSP_DB_QAS]
GO
/****** Object:  StoredProcedure [dbo].[Sp_IntakMaintenance_Delete]    Script Date: 12/05/2026 17:04:20 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE PROCEDURE [dbo].[Sp_IntakMaintenance_Delete]
    @INTAK_PERIOD VARCHAR(100),
	@CHANGED_DT_STR VARCHAR(100)

AS
BEGIN
	DECLARE  
		 @@COUNT INT
		,@@MSG varchar(max)='SUCCESS'
        ,@@COUNTDUPLICATE INT

	SET @@COUNT = (SELECT count(*) from TB_R_YELLOW_LINE_CY_STOCK_HEADER WHERE 
		INTAK_PERIOD = @INTAK_PERIOD
	 )

	IF @@COUNT = 0 
	BEGIN
		set @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPSTD013E')

		set @@MSG = REPLACE('MNSPSTD013E :' + @@MSG,'{0}','The selected record has been deleted by another user' )
	END
	
	IF @@MSG = 'SUCCESS'
	BEGIN
		SET @@COUNT = (SELECT count(*) from TB_M_INTAK_PERIOD WHERE 
			INTAK_PERIOD = @INTAK_PERIOD
		 )
	 
		IF @@COUNT = 0 
		BEGIN
			set @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPSTD013E')

			set @@MSG = REPLACE('MNSPSTD013E :' + @@MSG,'{0}','The selected record has been deleted by another user' )
		END
	END
	
	IF @@MSG = 'SUCCESS'
	BEGIN
		SET @@COUNT = (SELECT count(*) from TB_R_YELLOW_LINE_CY_STOCK_HEADER WHERE 
			INTAK_PERIOD = @INTAK_PERIOD
			AND (CHANGED_DT IS NOT NULL AND CONVERT(VARCHAR, CHANGED_DT, 121) <> @CHANGED_DT_STR)
		 )

		IF @@COUNT > 0 
		BEGIN
			set @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPSTD013E')

			set @@MSG = REPLACE('MNSPSTD013E :' + @@MSG,'{0}','The selected record has been updated by another user' )
		END
	END
	
	IF @@MSG = 'SUCCESS'
	BEGIN
		SET @@COUNT = (SELECT count(*) from TB_R_YELLOW_LINE_CY_STOCK_DETAIL WHERE 
			INTAK_PERIOD = @INTAK_PERIOD
		 )

		IF @@COUNT > 0 
		BEGIN
			set @@MSG = (select MSG_TEXT from TB_M_MESSAGE where MSG_ID = 'MNSPSTD013E')

			set @@MSG = REPLACE('MNSPSTD013E :' + @@MSG,'{0}','Cannot delete data, because data already have transaction' )
		END
	END
	
    IF @@MSG = 'SUCCESS'
	BEGIN
		DELETE A
		FROM TB_R_YELLOW_LINE_CY_STOCK_HEADER A
		WHERE INTAK_PERIOD = @INTAK_PERIOD
		
		DELETE A
		FROM TB_M_INTAK_PERIOD A
		WHERE INTAK_PERIOD = @INTAK_PERIOD
	END

	SELECT @@MSG AS RESULT
END
