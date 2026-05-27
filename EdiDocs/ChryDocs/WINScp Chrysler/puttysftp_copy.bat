set SCRIPT_FILE=commands.txt
echo cd /home/parts > %SCRIPT_FILE%
echo /chrysftp.bat >> %SCRIPT_FILE%
putty.exe -i ABBWINKEY_rsa.ppk parts@40.122.46.7 22 -m %SCRIPT_FILE% -t


 
 

