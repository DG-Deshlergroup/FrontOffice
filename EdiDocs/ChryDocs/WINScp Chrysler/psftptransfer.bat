echo off
echo sftp AMANDAMFG@emts.extra.chrysler.com > psftpchry.bat
echo cd Inbox/LOOPTEST >> psftpchry.bat
echo put TESTEDI >> psftpchry.bat
echo dir >> psftpchry.bat
echo quit >> psftpchry.bat

echo pause >> psftpchry.bat

psftp.exe -i ABBWINKEY_rsa.ppk parts@40.122.46.7 -b psftpchry.bat
cmd /k
