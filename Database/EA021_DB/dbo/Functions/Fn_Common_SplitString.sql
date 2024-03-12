

-- =============================================
-- Author		: FID.Ahmad Thabib abc
-- Create date	: 22-05-2023
-- Description	: Common Generate Log Process
-- =============================================

CREATE FUNCTION [dbo].[Fn_Common_SplitString] 
( 
    @string NVARCHAR(MAX), 
    @delimiter CHAR(1) 
) 
RETURNS @output TABLE(rownumber int,splitdata NVARCHAR(MAX) 
) 
BEGIN 
    DECLARE @start INT, @end INT,@seq int = 1

    SELECT @start = 1, @end = CHARINDEX(@delimiter, @string) 
    WHILE @start < LEN(@string) + 1 BEGIN 
        IF @end = 0  
            SET @end = LEN(@string) + 1
       
        INSERT INTO @output (rownumber, splitdata)  
        VALUES(@seq,SUBSTRING(@string, @start, @end - @start)) 
		set @seq = @seq + 1
        SET @start = @end + 1 
        SET @end = CHARINDEX(@delimiter, @string, @start)
        
    END 
    RETURN 
END