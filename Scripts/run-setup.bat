@echo off
cd /d "C:\Program Files\MySQL\MySQL Server *"
mysql -h localhost -u root -pgu2005@ < "c:\Users\szr\Desktop\pim v2\Scripts\setup-db.sql"
pause
