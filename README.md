# Coursework2 Assignment2
## Symmetric Searchable Encryption Scheme

__Demo Video Link:__

https://youtu.be/vJDQZlD-BlA

__Github Repository:__

https://github.com/muhammad-aftab93/Coursework2Assignment2/tree/master

Note: This is a Markdown document (.md extension), the best way to view it is to open this ReadMe file in Visual Studio Code and Rigth click on this file (in Visual Studio Code) and click "Open Preview".

__Requirements:__

1. "_.Net 6 & 7 SDKs_", Install .Net 6 and .Net 7 SDKs on you machine in order to compile and run this project.
2. "_Visual Studio_" (latest is recommended) to open project in "_Visual Studio_".
3. Install "_MS SQL Server_" and "_MS SQL Server Management Studio_" to create and connect to the database.

__How to setup this project:__
1. Unzip project zip file "_COMP.SEC.220_Coursework_II.zip_".
2. Open "_Coursework2Assignment2.sln_" file in _Visual Studio_.
3. Open "_Sql Server Management Studio (SSMS)_" and create new database named as "_SseScheme_".
4. Copy the script from file "_DatabaseScript.sql_" from path "_{project_root}/SseScheme.Database/DatabaseScript/_".
5. Right click on database and select "_New Query_", paste copied script and execute. It will create the required schema (Tables).
6. Now open file "_SDbContext.cs_" and update the "_Connection String_" according to your connection to the newly created database. You will find this file on this path "_{project_root/SseScheme.Database/Data/}_". This connection string will be used to make the connection to the database.
7. We are all set now and we can execute our project now by clicking "_Execute/Run_" button.

__How to run / test program:__
1. Press run button to run program in _Visual Studio_.
2. A menu will appear on the terminal. Menu options are listed below with their explanation.
    - __1. Setup__: Press 1 and then enter, this option will be selected only once for the very first time. It will encrypted all the files residing in the folder "_DataOwner/DataFiles_/" and upload them into the database.
    - __2. Keyword Search__: Press 2 and then enter, this option will be used for the searching the keyword in to the database and getting files which contains those keywords. The result / found files will be placed in the folder "UserSearch/DataFiles/". This option can be selected multiple times to search different keywords.
    - __3. Add New Files__: Press 3 and then enter, this option will be pick all files residing in folder "_DataOwner/DataFilesNew_" and upload them into the existing database or existing dictionary after encryption.
3. After every operation, it will ask if you want to go to main menu, press 'y' if you have any other operation to perform, otherwise, press 'n' to quit the program.


__Project Structure:__

Folder structure is as follows:

- __SseScheme__
    - __Collection__: This folder contains collection of different text files which can be used for encryption and creating word dictionaries in the database.
    - __DataOwner__: This folder contains everything related to the Data Owner and his operations.
        - __Cache__: This folder contains temporary files, for performing various operations on them.
        - __DataFiles__: Pick two files from the folder "_Collection_" and place into this folder for testing or demo purposes. You can either pick three or four files but keep in mind as number of files increases program takes more time to complete operations because of large number of words.
        - __DataFilesEncrypted__: This folder contains encrypted files which were taken from "_DataFiles_" folder.
        - __DataFilesNew__: This folder contains new files to be inserted in to the existing data dictionary or existing database.
        - __DataFilesNewEncrypted__: This folder contains new files to be inserted in encrypted form, originally taken from "_DataFilesNew_" folder.
        - __Keys__: This folder contains "_Private Key_" used for encryption and decryption of files.
        - __Insert.cs__: This file contains the function for inserting new data in already existed data dictionary/database.
        - __Setup.cs__: This file contains the function for initializing and setting up the database dictionary initially.
    - __Services__: This folder contains services used to perform different operations.
    - __UserSearch__: This folder contains everything related to user search operation.
        - __Cache__: This folder contains temporary files, for performing various operations on them.
        - __Data__: This folder also contains temporary files.
        - __DataFiles__: This folder contains final result files of user search operation.
        - __DataFilesEncrypted__: This folder contains encrypted version of files residing in "_DataFiles_" folder before being decrypted.
        - __Keys__: This folder contains the private key used to decrypted the data and files.
        - __Tmp__: This folder can be ignored, just for the temporary files generated during the program execution.
        - __UserSearch.cs__: This file contains the user search function to perform search over the encrypted database.
    - __Program.cs__: This file is an entry point for the program's control.
- __SseScheme.Database__
    - __Data__:
        - __SDbContext.cs__: This file contains the "_Connection String_" to make the connection with the database.
    - __DatabaseScript__: This folder contains the database script to create a new database with the exact schema.
    - __Entities__: This folder contains the class objects against the database tables.
    - __Migrations__: This folder is an auto-generated folder and must not be deleted. It contains database migrations. You can ignore this folder.
    - __Providers__: This folder contains the provider classes which are responsible for performing the database operations for instance fetching or inserting data into the database.
