# Run with PowerShell on a machine with MSSQLLocalDB. No application DB is used.
$ErrorActionPreference = 'Stop'
$project = Split-Path -Parent $PSScriptRoot
$name = 'XD11_Test_' + [guid]::NewGuid().ToString('N')
$server = 'Data Source=(localdb)\MSSQLLocalDB;Integrated Security=True;Pooling=False;'
$master = New-Object System.Data.SqlClient.SqlConnection ($server + 'Initial Catalog=master')
$db = New-Object System.Data.SqlClient.SqlConnection ($server + "Initial Catalog=$name")

function Invoke-XdSql([string]$sql, $connection = $db) {
    $cmd = $connection.CreateCommand()
    $cmd.CommandText = $sql
    try {
        $reader = $cmd.ExecuteReader()
        $table = New-Object System.Data.DataTable
        $table.Load($reader)
        $reader.Close()
        $table.Rows
    } finally { $cmd.Dispose() }
}

function Assert-Xd($condition, [string]$case) {
    if (!$condition) { throw "XD11 failed: $case" }
    Write-Host "PASS $case"
}

function Get-XdPicks([string]$numbers) {
    $rows = Invoke-XdSql "SELECT O.*, V.HeldVersion FROM #FixtureOrders O
        LEFT JOIN #Versions V ON O.CUSTOMER_ORDER_NO=V.CUSTOMER_ORDER_NO
        WHERE O.CUSTOMER_ORDER_NO IN (SELECT value FROM STRING_SPLIT('$numbers',','))
        ORDER BY CHARINDEX(O.CUSTOMER_ORDER_NO, '$numbers')"
    $picks = foreach ($r in $rows) {
        $pick = [ordered]@{Kind=$r.Kind; ORDER_DT=$r.ORDER_DT.ToString('yyyy-MM-dd'); SHIPPING_PART_NO=$r.SHIPPING_PART_NO
            CUSTOMER_ORDER_NO=$r.CUSTOMER_ORDER_NO; DESTINATION_CD='D'; DETAILED_ITEM_NO='0001'; SERIAL_NO='0000001'
            CUSTOMER_CD='C'; ORDER_TIME='120000'; QTY=$r.QTY}
        if ($r.Kind -eq 'O') {
            $pick.SUPPLIER_CD=$r.SUPPLIER_CD
            $pick.SUPPLIER_PLANT='1'
            $pick.ASN_NO='XD11-ASN'
            $pick.PO_NO=$r.PO_NO
        } else { $pick.HeldVersion=$r.HeldVersion }
        $pick
    }
    ConvertTo-Json -InputObject @($picks) -Depth 3 -Compress
}

function Test-XdChange($numbers, $code) {
    $json = Get-XdPicks $numbers
    $result = Invoke-XdSql "EXEC dbo.SP_XD11_CHANGE N'$json','1000','xd11.test'"
    Assert-Xd ($result.Code -eq $code) "$numbers -> $code (received $($result.Code))"
}

$created = $false
try {
    $master.Open()
    Invoke-XdSql "CREATE DATABASE [$name]" $master
    $created = $true
    $db.Open()
    foreach ($file in @('Tables/TB_R_INSTRUCTION_H','Tables/TB_R_INSTRUCTION_D','Tables/TB_R_H0253_ORDER_CONTROL_PRE',
            'Views/VW_XD11_CONTROL','Stored Procedures/SP_XD11_SEARCH','Stored Procedures/SP_XD11_EXPAND','Stored Procedures/SP_XD11_CHANGE')) {
        Invoke-XdSql (Get-Content (Join-Path $project "dbo/$file.sql") -Raw)
    }
    Invoke-XdSql @"
CREATE TABLE #FixtureOrders (Kind CHAR(1), CUSTOMER_ORDER_NO VARCHAR(8), ORDER_DT DATE, QTY INT, SUPPLIER_CD VARCHAR(4),
    SHIPPING_PART_NO VARCHAR(15), PO_NO VARCHAR(20), UPD_STATUS CHAR(1), ORDER_STATUS CHAR(1), ExtraUnits INT);
INSERT #FixtureOrders VALUES
('O','A1','20261111',2,'5238','PART','PO1','2','2',0),
('O','A2','20261111',2,'5238','PART','PO2','2','2',0),
('O','A3','20261111',2,'5238','PART','PO3','2','2',0),
('O','A4','20261111',4,'5238','PART','PO4','2','2',0),
('O','A5','20261111',1,'5238','PART','PO5','2','2',0),
('O','A6','20261113',1,'5238','PART','PO6','2','2',0),
('O','A7','20261111',2,'5238','PART','PO7','2','2',0),
('O','A8','20261111',2,'5238','PART','PO8','2','2',0),
('O','A9','20261111',2,'5238','PART','PO9','2','2',0),
('O','B1','20261111',2,'5238','PART','PO1','6','6',0),
('O','B2','20261111',2,'5238','PART','PO1','2','2',0),
('R','X1','20261113',1,'5238','PART','P01','6','6',0),
('R','X2','20261113',3,'5238','PART','P02','6','6',0),
('R','X3','20261112',2,'5238','PART','P03','6','6',2),
('R','X4','20261114',2,'5238','PART','P04','6','6',0),
('R','X5','20261113',2,'5238','PART','P05','6','6',0),
('R','X6','20261111',2,'5238','PART','P06','6','6',0),
('R','X7','20261110',2,'5238','PART','P07','6','6',0),
('R','X8','20261114',2,'5238','PART','P08','6','6',0),
('R','X9','20261112',1,'5238','PART','P09','6','6',0),
('R','Y1','20261114',1,'5238','PART','P10','6','6',0),
('R','Y2','20261114',2,'5238','PART','P11',NULL,'6',0),
('R','Y3','20261114',2,'5238','PART','P12',NULL,'7',0),
('R','Y4','20261114',2,'1111','PART','P13','6','6',0),
('R','Y5','20261114',2,'5238','PART2','P14','6','6',0),
('R','Y6','20261114',2,'5238','PART','P15','6','6',0),
('R','Y7','20261114',2,'5238','PART','P16','6','6',0),
('R','Y8','20261114',2,'5238','PART','P17','6','6',0);
INSERT dbo.TB_R_INSTRUCTION_H(ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT, [CASE], CREATED_BY, CREATED_DT)
SELECT DISTINCT ORDER_DT,SHIPPING_PART_NO,SUPPLIER_CD,'1',1,'seed','20261101' FROM #FixtureOrders;
INSERT dbo.TB_R_H0253_ORDER_CONTROL_PRE(CUSTOMER_CD, CUSTOMER_ORDER_NO, ORDER_DT, ORDER_TIME, DESTINATION_CD,
    DETAILED_ITEM_NO, SERIAL_NO, SHIPPING_PART_NO, UPD_STATUS, ORDER_STATUS, CREATE_BY, CREATE_DT)
SELECT 'C',CUSTOMER_ORDER_NO,ORDER_DT,'120000','D','0001','0000001',SHIPPING_PART_NO,UPD_STATUS,ORDER_STATUS,'seed','20261101'
FROM #FixtureOrders;
INSERT dbo.TB_R_INSTRUCTION_D(ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, SUPPLIER_PLANT, CUSTOMER_ORDER_NO,
    DESTINATION_CD, DETAILED_ITEM_NO, SERIAL_NO, SEQ_NO, ORDER_STATUS_QTY, PO_NO, PO_QTY, CASE_NO, HOLD_STS,
    ALREADY_SUBMIT_STS, ASN_NO, CREATED_BY, CREATED_DT)
SELECT ORDER_DT, SHIPPING_PART_NO, SUPPLIER_CD, '1', CUSTOMER_ORDER_NO, 'D','0001','0000001',CONCAT('000',N),1,PO_NO,0,
       CASE WHEN N<3 THEN 'CASE1' ELSE 'CASE2' END,
       CASE WHEN Kind='R' AND N<=QTY AND CUSTOMER_ORDER_NO<>'Y8' THEN '1' ELSE '0' END,
       CASE WHEN Kind='O' THEN '1' ELSE '0' END, CASE WHEN Kind='O' THEN 'XD11-ASN' END, 'seed','2026-11-30T23:59:59.997'
FROM #FixtureOrders CROSS JOIN (VALUES(1),(2),(3),(4)) U(N) WHERE N<=QTY+ExtraUnits;
CREATE TABLE #Versions (ORDER_DT DATE,PART VARCHAR(15),CUSTOMER_ORDER_NO VARCHAR(8),DEST VARCHAR(7),
    ITEM VARCHAR(4),SERIAL VARCHAR(7),CUSTOMER VARCHAR(7),ORDER_TIME VARCHAR(6),QTY INT,HeldVersion VARCHAR(64));
INSERT #Versions EXEC dbo.SP_XD11_EXPAND '1000';
"@
    $search = "EXEC dbo.SP_XD11_SEARCH '20261130','20261130','11-AS','','','1000',1,10"
    $page = @(Invoke-XdSql $search)
    Assert-Xd ($page.Count -eq 10 -and $page[0].TotalCount -eq 11 -and $page[0].ReplacementStatus -eq 'Need') 'Inclusive date, substring, paging'
    Assert-Xd (($page | Where-Object CUSTOMER_ORDER_NO -eq 'A4').Cases -eq 'CASE1, CASE2') 'Distinct cases per original'
    Assert-Xd ((Invoke-XdSql "EXEC dbo.SP_XD11_SEARCH '20261130','20261130','','6','No Need','1000',1,10").CUSTOMER_ORDER_NO -eq 'B1') 'Receive filter'
    Assert-Xd (!(Invoke-XdSql "EXEC dbo.SP_XD11_SEARCH '20261130','20261130','','','','1111',1,10")) 'Company scope'
    $pool = @(Invoke-XdSql "EXEC dbo.SP_XD11_EXPAND '5238'")
    Assert-Xd ($pool.CUSTOMER_ORDER_NO -contains 'Y2' -and !($pool.CUSTOMER_ORDER_NO -match 'Y[348]')) 'Expand status, scope and held cases'
    Assert-Xd (($pool | Where-Object CUSTOMER_ORDER_NO -eq 'X3').QTY -eq 2) 'Partial hold despite zero PO balance'
    Test-XdChange 'A1' M1
    Test-XdChange 'B1,X3' M2
    Test-XdChange 'A1,Y2' M4
    Test-XdChange 'A1,X6' M4
    Test-XdChange 'A1,X7' M4
    Test-XdChange 'A4,X3' M6
    Test-XdChange 'A1,Y4' M8
    Test-XdChange 'A1,Y5' M8
    Test-XdChange 'A4,X4,X6' M4
    Invoke-XdSql "UPDATE dbo.TB_R_INSTRUCTION_D SET CASE_NO='SWAP' WHERE CUSTOMER_ORDER_NO='Y6' AND SEQ_NO='0001'"
    Test-XdChange 'A1,Y6' M4
    Invoke-XdSql "UPDATE dbo.TB_R_INSTRUCTION_D SET HOLD_STS='0' WHERE CUSTOMER_ORDER_NO='Y6'"
    Test-XdChange 'A1,Y6' M4
    Invoke-XdSql "UPDATE dbo.TB_R_H0253_ORDER_CONTROL_PRE SET CANCEL_MAPPED_FLAG='1' WHERE CUSTOMER_ORDER_NO='B2'"
    Test-XdChange 'B2,X3' M5
    Invoke-XdSql "INSERT dbo.TB_R_H0253_ORDER_CONTROL_PRE(CUSTOMER_CD,CUSTOMER_ORDER_NO,ORDER_DT,ORDER_TIME,DESTINATION_CD,DETAILED_ITEM_NO,SERIAL_NO,SHIPPING_PART_NO,UPD_STATUS,CREATE_BY,CREATE_DT)
        VALUES('C','A9','20261111','120001','D','0001','0000001','PART','2','seed','20261101')"
    Test-XdChange 'A9,X3' M10
    Invoke-XdSql "CREATE TRIGGER dbo.TestWriteError ON dbo.TB_R_H0253_ORDER_CONTROL_PRE AFTER UPDATE AS THROW 51012, 'XD11 test write error',1;"
    try { Test-XdChange 'A1,X3' OK; throw 'Write failure not detected' }
    catch { if ($_.Exception.Message -notlike '*XD11 test write error*') { throw } }
    Invoke-XdSql "DROP TRIGGER dbo.TestWriteError"
    Assert-Xd (!(Invoke-XdSql "SELECT 1 FROM dbo.TB_R_INSTRUCTION_D WHERE CHANGED_DT IS NOT NULL UNION ALL SELECT 1 FROM dbo.TB_R_H0253_ORDER_CONTROL_PRE WHERE CHANGED_DT IS NOT NULL")) 'Rollback includes audit'
    Test-XdChange 'A2,A1,X2,X1' OK
    $pairs = @(Invoke-XdSql "SELECT * FROM dbo.TB_R_INSTRUCTION_D WHERE CUSTOMER_ORDER_NO IN ('A1','A2') ORDER BY CUSTOMER_ORDER_NO,SEQ_NO")
    Assert-Xd (($pairs.CUSTOMER_ORDER_NO_REPLACEMENT -join ',') -eq 'X1,X2,X2,X2' -and ($pairs.ORDER_STATUS_QTY_REPLACEMENT -join ',') -eq '1,3,3,3') 'Multi-PO FIFO and shared candidate'
    Test-XdChange 'A1,X1' M3
    Test-XdChange 'A3,X2' M7
    Test-XdChange 'A3,X3' OK
    Invoke-XdSql "UPDATE dbo.TB_R_INSTRUCTION_D SET HOLD_STS='1' WHERE CUSTOMER_ORDER_NO='X3'"
    Test-XdChange 'A4,X4,X5' OK
    Test-XdChange 'A6,A5,Y1,X9' OK
    Invoke-XdSql "UPDATE dbo.TB_R_H0253_ORDER_CONTROL_PRE SET REPLACEMENT_USED_FLAG=NULL WHERE CUSTOMER_ORDER_NO='X1'"
    $remaining = @(Invoke-XdSql "EXEC dbo.SP_XD11_EXPAND '1000'")
    Assert-Xd (!($remaining.CUSTOMER_ORDER_NO -match 'X[123459]|Y1')) 'Used, historical and later-held candidates remain excluded'
    $saved = @(Invoke-XdSql "EXEC dbo.SP_XD11_SEARCH '20261130','20261130','','2','Already Replacement','1000',1,0")
    $split = ($saved | Where-Object CUSTOMER_ORDER_NO -eq 'A4').ReplacementJson | ConvertFrom-Json
    Assert-Xd ($saved.Count -eq 6 -and ($split.CUSTOMER_ORDER_NO -join ',') -eq 'X5,X4' -and ($split.QTY -join ',') -eq '2,2') 'Export projection and reversed selection'
    Assert-Xd (!(Invoke-XdSql "SELECT 1 FROM dbo.TB_R_INSTRUCTION_D WHERE PO_QTY<>0 OR (HOLD_STS='1' AND CHANGED_BY IS NOT NULL)")) 'Candidate details and PO balances unchanged'

    # Race two separate database sessions over the same candidate.
    $other = New-Object System.Data.SqlClient.SqlConnection $db.ConnectionString
    try {
        $other.Open()
        $a = $db.CreateCommand()
        $b = $other.CreateCommand()
        $a.CommandText = "EXEC dbo.SP_XD11_CHANGE N'$(Get-XdPicks 'A7,X8')','1000','first'"
        $b.CommandText = "EXEC dbo.SP_XD11_CHANGE N'$(Get-XdPicks 'A8,X8')','1000','second'"
        $first = $a.ExecuteScalarAsync()
        $second = $b.ExecuteScalarAsync()
        $results = @($first.GetAwaiter().GetResult(), $second.GetAwaiter().GetResult()) | Sort-Object
        Assert-Xd (($results -join ',') -eq 'M7,OK') 'Only one concurrent writer succeeds'
    } finally { $other.Dispose() }
} finally {
    $db.Dispose()
    if ($created -and $name -match '^XD11_Test_[0-9a-f]{32}$') { Invoke-XdSql "DROP DATABASE [$name]" $master }
    $master.Dispose()
}
