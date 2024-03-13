-- =============================================
-- Author		: FID.Ahmad Thabib
-- Create date	: 22-05-2023
-- Description	: Common Function Filter Param Grid
-- =============================================

CREATE FUNCTION [dbo].[Fn_Common_FilterParam]
(
 @Param varchar(MAX)
)
RETURNS varchar(MAX)
AS
BEGIN
   DECLARE @Filter AS VARCHAR(MAX)='',
   @Column varchar(100),
   @Type varchar(MAX),
   @Value varchar(MAX),
   @Row int=1

   /*
   IF (COALESCE (@Param,'')<>'')
   BEGIN
	   SET @Param = Replace(@Param, '|', '.');
	   SELECT @Column = ParseName(@Param, 3); 
	   SELECT @Type=ParseName(@Param, 2);
	   SELECT @Value=ParseName(@Param, 1);

	   IF (@Type = 'begins with')
	   BEGIN
		SET @Filter ='AND '+@Column+' LIKE + ISNULL('''+@Value+''','''') +''%'''
	   END
	   ELSE IF (@Type = 'contains')
	   BEGIN
		SET @Filter ='AND '+@Column+' LIKE + ''%'' + ISNULL('''+@Value+''','''') +''%'''
	   END
	   ELSE IF (@Type = 'does not contain')
	   BEGIN
		SET @Filter ='AND '+@Column+' NOT LIKE + ''%'' + ISNULL('''+@Value+''','''') +''%'''
	   END
	   ELSE IF (@Type = 'does not Equal')
	   BEGIN
		SET @Filter ='AND '+@Column+' <> ISNULL('''+@Value+''','''')'
	   END
	   ELSE IF (@Type = 'end with')
	   BEGIN
		SET @Filter ='AND '+@Column+' LIKE + ''%'' + ISNULL('''+@Value+''','''') '
	   END
	   ELSE IF (@Type = 'equals')
	   BEGIN
		SET @Filter ='AND '+@Column+' = ISNULL('''+@Value+''','''')'
	   END
   END
   */


   IF (COALESCE (@Param,'')<>'')
   BEGIN
	   SET @Param = Replace(@Param, '|', '.');
	   SELECT @Column = ParseName(@Param, 3); 
	   SELECT @Type=ParseName(@Param, 2);
	   SELECT @Value=ParseName(@Param, 1);

	   IF (@Type = 'begins_with')
	   BEGIN
		SET @Filter ='AND '+@Column+' LIKE + ISNULL('''+@Value+''','''') +''%'''
	   END
	   ELSE IF (@Type = 'contains')
	   BEGIN
		SET @Filter ='AND '+@Column+' LIKE + ''%'' + ISNULL('''+@Value+''','''') +''%'''
	   END
	   ELSE IF (@Type = 'does_not_contain')
	   BEGIN
		SET @Filter ='AND '+@Column+' NOT LIKE + ''%'' + ISNULL('''+@Value+''','''') +''%'''
	   END
	   ELSE IF (@Type = 'does_not_equal')
	   BEGIN
		SET @Filter ='AND '+@Column+' <> ISNULL('''+@Value+''','''')'
	   END
	   ELSE IF (@Type = 'end_with')
	   BEGIN
		SET @Filter ='AND '+@Column+' LIKE + ''%'' + ISNULL('''+@Value+''','''') '
	   END
	   ELSE IF (@Type = 'equals')
	   BEGIN
		SET @Filter ='AND '+@Column+' = ISNULL('''+@Value+''','''')'
	   END
   END

   RETURN @Filter

END