SELECT COUNT(1)
FROM
(
    SELECT D.PART_NO, D.PERIOD
    FROM dbo.TB_M_PART_CANDIDATE_DEST D
    WHERE (ISNULL(@PERIOD, '') = '' OR D.PERIOD = @PERIOD)
      AND (ISNULL(@PART_NO, '') = '' OR CHARINDEX(',' + D.PART_NO + ',', ',' + @PART_NO + ',') > 0)
      AND (ISNULL(@SYNC_STATUS, '') = '' OR CHARINDEX(',' + ISNULL(D.SYNC_STATUS, '') + ',', ',' + @SYNC_STATUS + ',') > 0)
    GROUP BY D.PART_NO, D.PERIOD
) CandidateGroups
