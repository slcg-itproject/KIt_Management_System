$ErrorActionPreference='Stop'
$source=(Resolve-Path 'CG_Dashboard').Path
$testRoot=(Resolve-Path 'tests').Path
$stage=[IO.Path]::GetFullPath((Join-Path $testRoot 'equipment-upload-staging'))
if(-not $stage.StartsWith($testRoot+[IO.Path]::DirectorySeparatorChar,[StringComparison]::OrdinalIgnoreCase)){throw 'Unsafe staging path'}
if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Recurse -Force}
New-Item -ItemType Directory -Path $stage,(Join-Path $stage 'bin'),(Join-Path $stage 'css'),(Join-Path $stage 'bootstrap\css'),(Join-Path $stage 'bootstrap\js'),(Join-Path $stage 'datatables\css'),(Join-Path $stage 'datatables\js'),(Join-Path $stage 'fontawesome\css'),(Join-Path $stage 'imgs') -Force | Out-Null
foreach($name in @('Site1.Master','Web.config','Home.aspx','AccessDenied.aspx','IT_Equipment_Import.aspx')){Copy-Item (Join-Path $source $name) (Join-Path $stage $name)}
foreach($name in @('slcg-theme.css','it-equipment.css','CustomStyleSheet.css','home-dashboard.css')){Copy-Item (Join-Path $source "css\$name") (Join-Path $stage 'css')}
foreach($name in @('bootstrap\css\bootstrap.min.css','bootstrap\js\bootstrap.bundle.min.js','bootstrap\js\jquery.slim.min.js','bootstrap\js\sweetalert2@11.js','datatables\css\dataTables.dataTables.min.css','datatables\js\dataTables.min.js','fontawesome\css\all.css','imgs\slcg-crest.png')){Copy-Item (Join-Path $source $name) (Join-Path $stage $name)}
Get-ChildItem (Join-Path $source 'bin') -File | Where-Object Extension -in @('.dll','.pdb') | Copy-Item -Destination (Join-Path $stage 'bin')
Copy-Item (Join-Path $source 'bin\roslyn') (Join-Path $stage 'bin\roslyn') -Recurse
@'
<%@ Page Language="C#" %><script runat="server">protected void Page_Load(object sender,EventArgs e){Session["NIC_Number"]="882403211v";Session["User_type"]="Admin";Session["Login_ID"]="882403211v";Session["Name_with_Initials"]="Equipment Test Admin";Response.Redirect("IT_Equipment_Import.aspx");}</script>
'@ | Set-Content (Join-Path $stage 'FixtureSession.aspx')
$cookies=New-Object System.Net.CookieContainer
function Get-Page([string]$url){
 $request=[System.Net.HttpWebRequest][System.Net.WebRequest]::Create($url);$request.CookieContainer=$cookies;$request.Timeout=900000
 $response=$request.GetResponse();try{$reader=New-Object IO.StreamReader($response.GetResponseStream());try{return $reader.ReadToEnd()}finally{$reader.Dispose()}}finally{$response.Dispose()}
}
function Fields([string]$html){
 $fields=New-Object System.Collections.Specialized.NameValueCollection
 foreach($m in [regex]::Matches($html,'<input\b[^>]*type="hidden"[^>]*>','IgnoreCase')){
  $name=[regex]::Match($m.Value,'name="([^"]+)"').Groups[1].Value
  $value=[regex]::Match($m.Value,'value="([^"]*)"').Groups[1].Value
  if($name){$fields.Add([System.Net.WebUtility]::HtmlDecode($name),[System.Net.WebUtility]::HtmlDecode($value))}
 }
 return ,$fields
}
function MultipartField($stream,[string]$boundary,[string]$name,[string]$value){
 $text="--$boundary`r`nContent-Disposition: form-data; name=`"$name`"`r`n`r`n$value`r`n"
 $bytes=[Text.Encoding]::UTF8.GetBytes($text);$stream.Write($bytes,0,$bytes.Length)
}
$server=$null
try{
 $server=Start-Process -FilePath 'C:\Program Files\IIS Express\iisexpress.exe' -ArgumentList @("/path:$stage",'/port:13157','/systray:false') -WindowStyle Hidden -PassThru
 Start-Sleep -Seconds 3
 $base='http://localhost:13157/'
 $html=Get-Page ($base+'FixtureSession.aspx')
 $fields=Fields $html
 $button=[regex]::Match($html,'name="([^"]*uploadButton)"').Groups[1].Value
 $fileField=[regex]::Match($html,'name="([^"]*\$file)"').Groups[1].Value
 if(-not $button -or -not $fileField){throw 'Upload controls were not rendered for the authorized administrator.'}
 $filePath='D:\ONGOING\CG_Dashboard\IT Equipment Management System For Many Users.accdb'
 $fileInfo=Get-Item -LiteralPath $filePath
 $boundary='----SLCGEquipmentUpload'+[guid]::NewGuid().ToString('N')
 $prefix=New-Object IO.MemoryStream
 foreach($name in $fields.AllKeys){MultipartField $prefix $boundary $name $fields[$name]}
 MultipartField $prefix $boundary $button 'Upload and preview'
 $fileHead="--$boundary`r`nContent-Disposition: form-data; name=`"$fileField`"; filename=`"equipment-upload-test.accdb`"`r`nContent-Type: application/octet-stream`r`n`r`n"
 $head=[Text.Encoding]::UTF8.GetBytes($fileHead);$prefix.Write($head,0,$head.Length)
 $tail=[Text.Encoding]::UTF8.GetBytes("`r`n--$boundary--`r`n")
 $request=[System.Net.HttpWebRequest][System.Net.WebRequest]::Create($base+'IT_Equipment_Import.aspx')
 $request.Method='POST';$request.CookieContainer=$cookies;$request.ContentType="multipart/form-data; boundary=$boundary";$request.ContentLength=$prefix.Length+$fileInfo.Length+$tail.Length
 $request.AllowWriteStreamBuffering=$false;$request.Timeout=900000;$request.ReadWriteTimeout=900000
 $stream=$request.GetRequestStream()
 try{$prefix.Position=0;$prefix.CopyTo($stream);$input=[IO.File]::OpenRead($filePath);try{$input.CopyTo($stream,1048576)}finally{$input.Dispose()};$stream.Write($tail,0,$tail.Length)}finally{$stream.Dispose();$prefix.Dispose()}
 $response=$request.GetResponse();try{$reader=New-Object IO.StreamReader($response.GetResponseStream());try{$preview=$reader.ReadToEnd()}finally{$reader.Dispose()}}finally{$response.Dispose()}
 if($preview -notmatch 'Examined 2315 rows'){throw 'Upload preview did not show the expected Access row count.'}
 Write-Output '512 MB .accdb upload and preview passed.'
 $fields=Fields $preview
 $apply=[regex]::Match($preview,'name="([^"]*applyButton)"').Groups[1].Value
 if(-not $apply){throw 'Synchronization action missing after preview.'}
 $fields.Add($apply,'Synchronize with SQL Server')
 $pairs=@();foreach($name in $fields.AllKeys){$pairs += [uri]::EscapeDataString($name)+'='+[uri]::EscapeDataString($fields[$name])}
 $body=[Text.Encoding]::UTF8.GetBytes($pairs -join '&')
 $post=[System.Net.HttpWebRequest][System.Net.WebRequest]::Create($base+'IT_Equipment_Import.aspx')
 $post.Method='POST';$post.CookieContainer=$cookies;$post.ContentType='application/x-www-form-urlencoded';$post.ContentLength=$body.Length;$post.Timeout=900000
 $out=$post.GetRequestStream();try{$out.Write($body,0,$body.Length)}finally{$out.Dispose()}
 $response=$post.GetResponse();try{$reader=New-Object IO.StreamReader($response.GetResponseStream());try{$result=$reader.ReadToEnd()}finally{$reader.Dispose()}}finally{$response.Dispose()}
 if($result -notmatch 'Import [0-9]+ completed'){throw 'Synchronization postback did not complete.'}
 Write-Output 'Synchronization postback passed and temporary upload was removed.'
}finally{
 if($server){Stop-Process -Id $server.Id -Force -ErrorAction SilentlyContinue}
 Start-Sleep -Seconds 3
 if(Test-Path -LiteralPath $stage){Remove-Item -LiteralPath $stage -Recurse -Force -ErrorAction SilentlyContinue}
}
