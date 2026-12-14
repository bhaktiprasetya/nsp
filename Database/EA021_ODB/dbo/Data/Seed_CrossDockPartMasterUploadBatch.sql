IF NOT EXISTS (
    SELECT 1
    FROM dbo.TB_M_BATCH
    WHERE BATCH_ID = 'CrossDockPartMasterUpload'
)
BEGIN
    INSERT INTO dbo.TB_M_BATCH
    (
        BATCH_ID,
        PROJECT_CODE,
        BATCH_NAME,
        PRIORITY_LEVEL,
        CONCURRENCY_FLAG,
        GROUP_ID,
        RUNNING_COUNT,
        RUN_AS,
        SHELL,
        CREATE_BY,
        CREATE_DT,
        UPDATE_BY,
        UPDATE_DT,
        SUPPORT_ID
    )
    VALUES
    (
        'CrossDockPartMasterUpload',
        'NSP',
        'Cross Dock Part Master Upload',
        0,
        1,
        'NSP',
        0,
        'Administrator',
        'D:\01_projects\nsp\local\EA021_NSP_BATCH\NSPBatch.exe',
        'fid',
        GETDATE(),
        'fid',
        GETDATE(),
        '1'
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.TB_M_BATCH
    WHERE BATCH_ID = 'CrossDockPartMasterDADCalculation'
)
BEGIN
    INSERT INTO dbo.TB_M_BATCH
    (
        BATCH_ID, PROJECT_CODE, BATCH_NAME, PRIORITY_LEVEL, CONCURRENCY_FLAG,
        GROUP_ID, RUNNING_COUNT, RUN_AS, SHELL, CREATE_BY, CREATE_DT,
        UPDATE_BY, UPDATE_DT, SUPPORT_ID
    )
    VALUES
    (
        'CrossDockPartMasterDADCalculation', 'NSP', 'Cross Dock Part Master DAD Calculation',
        0, 1, 'NSP', 0, 'Administrator',
        'D:\01_projects\nsp\local\EA021_NSP_BATCH\NSPBatch.exe',
        'SYSTEM', GETDATE(), 'SYSTEM', GETDATE(), '1'
    );
END;

IF NOT EXISTS (
    SELECT 1
    FROM dbo.TB_M_BATCH
    WHERE BATCH_ID = 'CrossDockPartDestinationMappingUpload'
)
BEGIN
    INSERT INTO dbo.TB_M_BATCH
    (
        BATCH_ID,
        PROJECT_CODE,
        BATCH_NAME,
        PRIORITY_LEVEL,
        CONCURRENCY_FLAG,
        GROUP_ID,
        RUNNING_COUNT,
        RUN_AS,
        SHELL,
        CREATE_BY,
        CREATE_DT,
        UPDATE_BY,
        UPDATE_DT,
        SUPPORT_ID
    )
    VALUES
    (
        'CrossDockPartDestinationMappingUpload',
        'NSP',
        'Cross Dock Part Destination Mapping Upload',
        0,
        1,
        'NSP',
        0,
        'Administrator',
        'D:\01_projects\nsp\local\EA021_NSP_BATCH\NSPBatch.exe',
        'fid',
        GETDATE(),
        'fid',
        GETDATE(),
        '1'
    );
END;
