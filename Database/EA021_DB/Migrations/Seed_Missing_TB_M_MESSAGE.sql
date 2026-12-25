-- Source: localhost.EA021_NSP_DB.dbo.TB_M_MESSAGE
-- Run in EA021_DB. Set @DownloadOnly to 1 for the three Report Painter download messages.
SET NOCOUNT ON;
DECLARE @DownloadOnly bit = 0;

INSERT INTO dbo.TB_M_MESSAGE (MSG_ID, MSG_TYPE, MSG_TEXT, CREATED_BY, CREATED_DT)
OUTPUT inserted.MSG_ID, inserted.MSG_TYPE, inserted.MSG_TEXT
SELECT src.MSG_ID, src.MSG_TYPE, src.MSG_TEXT, LEFT(ORIGINAL_LOGIN(), 20), GETDATE()
FROM (VALUES
    (1, 'MNSP0403001I', 'I', 'Click {0} to download the file'),
    (1, 'MNSPSTD024I',  'I', 'Upload {0} is processing with process ID {1}. Please see Log Monitoring for detail result.'),
    (1, 'MNSPSTD028E',  'E', '{0} should be less than or equal with {1}'),
    (0, 'MNSP0401002E', 'E', 'Query text should not contains these word(s) = {0}'),
    (0, 'MNSPSTD141E',  'E', 'Line {0} : Part No {1} Supplier Code {2} ' + CHAR(13) + CHAR(10)
                             + 'Supplier Plant Code {3} Valid From {4} Valid To {5} duplicate data with line {6}'),
    (0, 'MNSPSTD142E',  'E', 'RTEDATE = {0} invalid, must be greater than or equal to the current date.'),
    (0, 'MNSPSTD143E',  'E', 'Data duplicate in line {0}. Remove duplicate before upload')
) AS src(IsDownload, MSG_ID, MSG_TYPE, MSG_TEXT)
WHERE (@DownloadOnly = 0 OR src.IsDownload = 1)
  AND NOT EXISTS (
      SELECT 1
      FROM dbo.TB_M_MESSAGE AS existing WITH (UPDLOCK, HOLDLOCK)
      WHERE existing.MSG_ID = src.MSG_ID
  );
