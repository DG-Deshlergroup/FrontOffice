ssh.cmd
@echo on
plink.exe -i ABBWINKEY_rsa.ppk parts@40.122.46.7 command < 'script.txt' read remote command(s) from script.txt

 
 

