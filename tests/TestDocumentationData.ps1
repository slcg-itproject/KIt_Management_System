$ErrorActionPreference = 'Stop'
$config = [xml](Get-Content (Join-Path $PSScriptRoot '..\CG_Dashboard\Web.config') -Raw)
$connectionString = ($config.configuration.connectionStrings.add | Where-Object { $_.name -eq 'CGDash' }).connectionString
$connection = New-Object System.Data.SqlClient.SqlConnection($connectionString)
$connection.Open()
$transaction = $connection.BeginTransaction()
try {
    $suffix = [guid]::NewGuid().ToString('N').Substring(0, 12)
    $book = $connection.CreateCommand()
    $book.Transaction = $transaction
    $book.CommandText = 'INSERT INTO dbo.BookReferences (BookTitle,AuthorName,PublicationYear,ISBN,SubjectCategory,CreatedBy) OUTPUT INSERTED.BookID VALUES (@title,@author,@year,@isbn,@category,@by)'
    $book.Parameters.AddWithValue('@title', 'QA Reference ' + $suffix) | Out-Null
    $book.Parameters.AddWithValue('@author', 'QA Author') | Out-Null
    $book.Parameters.AddWithValue('@year', 2026) | Out-Null
    $book.Parameters.AddWithValue('@isbn', 'QA-' + $suffix) | Out-Null
    $book.Parameters.AddWithValue('@category', 'QA Category') | Out-Null
    $book.Parameters.AddWithValue('@by', 'QA') | Out-Null
    $bookId = [int]$book.ExecuteScalar()
    if ($bookId -le 0) { throw 'Book insert failed' }

    $check = $connection.CreateCommand()
    $check.Transaction = $transaction
    $check.CommandText = 'SELECT COUNT(1) FROM dbo.BookReferences WHERE BookID=@id AND BookTitle LIKE @title AND AuthorName LIKE @author AND ISBN=@isbn AND PublicationYear=@year AND IsActive=1'
    $check.Parameters.AddWithValue('@id', $bookId) | Out-Null
    $check.Parameters.AddWithValue('@title', '%Reference%') | Out-Null
    $check.Parameters.AddWithValue('@author', '%Author%') | Out-Null
    $check.Parameters.AddWithValue('@isbn', 'QA-' + $suffix) | Out-Null
    $check.Parameters.AddWithValue('@year', 2026) | Out-Null
    if ([int]$check.ExecuteScalar() -ne 1) { throw 'Combined book search failed' }
    $book.CommandText = 'UPDATE dbo.BookReferences SET Publisher=@publisher,UpdatedAt=SYSUTCDATETIME() WHERE BookID=@id'
    $book.Parameters.Clear()
    $book.Parameters.AddWithValue('@publisher', 'QA Publisher') | Out-Null
    $book.Parameters.AddWithValue('@id', $bookId) | Out-Null
    if ($book.ExecuteNonQuery() -ne 1) { throw 'Book update failed' }
    $book.CommandText = 'UPDATE dbo.BookReferences SET IsActive=0 WHERE BookID=@id'
    $book.Parameters.Clear()
    $book.Parameters.AddWithValue('@id', $bookId) | Out-Null
    if ($book.ExecuteNonQuery() -ne 1) { throw 'Book delete failed' }

    foreach ($item in @(
        @{ Table='CG'; Date='SignalDate'; Description='DTG' },
        @{ Table='DG_Memo'; Date='MemoDate'; Description='Memo_Description' },
        @{ Table='AdminMeeting'; Date='AdminDate'; Description='Admin_Minute_Description' }
    )) {
        $command = $connection.CreateCommand()
        $command.Transaction = $transaction
        $command.CommandText = "INSERT INTO dbo.[$($item.Table)] ([$($item.Date)],PdfPath,[$($item.Description)],SubjectTitle,ReferenceNo,PersonName,OriginalFileName) OUTPUT INSERTED.ID VALUES (@date,@path,@description,@title,@reference,@person,@filename)"
        $command.Parameters.AddWithValue('@date', [datetime]'2026-11-21') | Out-Null
        $command.Parameters.AddWithValue('@path', '~/App_Data/DocumentArchive/qa.pdf') | Out-Null
        $command.Parameters.AddWithValue('@description', 'QA description') | Out-Null
        $command.Parameters.AddWithValue('@title', 'QA title ' + $suffix) | Out-Null
        $command.Parameters.AddWithValue('@reference', 'QA-' + $suffix) | Out-Null
        $command.Parameters.AddWithValue('@person', 'QA Person') | Out-Null
        $command.Parameters.AddWithValue('@filename', 'qa.pdf') | Out-Null
        $id = [int]$command.ExecuteScalar()
        if ($id -le 0) { throw "Document insert failed: $($item.Table)" }
        $command.CommandText = "SELECT COUNT(1) FROM dbo.[$($item.Table)] WHERE ID=@id AND [$($item.Date)]=@date AND SubjectTitle LIKE @title AND ReferenceNo=@reference AND PersonName LIKE @person AND IsActive=1"
        $command.Parameters.AddWithValue('@id', $id) | Out-Null
        $command.Parameters['@title'].Value = '%title%'
        $command.Parameters['@person'].Value = '%Person%'
        if ([int]$command.ExecuteScalar() -ne 1) { throw "Document combined search failed: $($item.Table)" }
        $command.CommandText = "UPDATE dbo.[$($item.Table)] SET SubjectTitle=@title WHERE ID=@id"
        $command.Parameters['@title'].Value = 'QA updated title'
        if ($command.ExecuteNonQuery() -ne 1) { throw "Document update failed: $($item.Table)" }
        $command.CommandText = "UPDATE dbo.[$($item.Table)] SET IsActive=0 WHERE ID=@id"
        if ($command.ExecuteNonQuery() -ne 1) { throw "Document delete failed: $($item.Table)" }
    }
    Write-Output 'Book and all three document table insert/search/update/delete checks passed (transaction rolled back).'
}
finally {
    $transaction.Rollback()
    $connection.Dispose()
}
