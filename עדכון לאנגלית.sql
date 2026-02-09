--UPDATE Categories SET CategoryName = 'Elderly Assistance' WHERE CategoryID = 1;
--UPDATE Categories SET CategoryName = 'Children Education Support' WHERE CategoryID = 2;
--UPDATE Categories SET CategoryName = 'Environmental Protection' WHERE CategoryID = 3;
--UPDATE Categories SET CategoryName = 'Emergency Aid' WHERE CategoryID = 4;
--UPDATE Categories SET CategoryName = 'Medical & Health Support' WHERE CategoryID = 5;
--UPDATE Categories SET CategoryName = 'Community Activities' WHERE CategoryID = 6;
--UPDATE Categories SET CategoryName = 'Culture and Leisure' WHERE CategoryID = 7;
--UPDATE Categories SET CategoryName = 'Animals and Farms' WHERE CategoryID = 8;
--UPDATE Categories SET CategoryName = 'Sports and Health' WHERE CategoryID = 9;
--UPDATE Categories SET CategoryName = 'Food Donations' WHERE CategoryID = 10;
--UPDATE Categories SET CategoryName = 'Technology Assistance' WHERE CategoryID = 11;
--UPDATE Categories SET CategoryName = 'Mental Support' WHERE CategoryID = 12;
--UPDATE Categories SET CategoryName = 'Educational Activities' WHERE CategoryID = 13;
--UPDATE Categories SET CategoryName = 'Legal Assistance' WHERE CategoryID = 14;
--UPDATE Categories SET CategoryName = 'At-Risk Youth Support' WHERE CategoryID = 15;
--UPDATE Categories SET CategoryName = 'Support for Disabled Adults' WHERE CategoryID = 16;
--UPDATE Categories SET CategoryName = 'Single Parents Support' WHERE CategoryID = 17;
--UPDATE Categories SET CategoryName = 'Support for Sick Children' WHERE CategoryID = 18;
--UPDATE Categories SET CategoryName = 'Refugee Community Support' WHERE CategoryID = 19;
--UPDATE Categories SET CategoryName = 'Refugees and Asylum Seekers Support' WHERE CategoryID = 20;
--UPDATE Categories SET CategoryName = 'Social Assistance' WHERE CategoryID = 21;
----UPDATE Categories SET CategoryName = 'Chronic Illness Support' WHERE CategoryID = 22;
----UPDATE Categories SET CategoryName = 'Environmental Activities' WHERE CategoryID = 23;
----UPDATE Categories SET CategoryName = 'Art Activities' WHERE CategoryID = 24;
----UPDATE Categories SET CategoryName = 'Sports Activities' WHERE CategoryID = 25;
----UPDATE Categories SET CategoryName = 'Clothing Donations' WHERE CategoryID = 26;
----UPDATE Categories SET CategoryName = 'Daycare Assistance' WHERE CategoryID = 27;
----UPDATE Categories SET CategoryName = 'Summer Camp Assistance' WHERE CategoryID = 28;
----UPDATE Categories SET CategoryName = 'Community Assistance' WHERE CategoryID = 29;
----UPDATE Categories SET CategoryName = 'Public Volunteering' WHERE CategoryID = 30;
--UPDATE Users
--SET FullName = CASE VolunteerID
--    WHEN 1 THEN 'Daniel Cohen'
--    WHEN 2 THEN 'Noa Levi'
--    WHEN 3 THEN 'Amit Rosen'
--    WHEN 4 THEN 'Yael Friedman'
--    WHEN 5 THEN 'David Katz'
--    WHEN 6 THEN 'Maya Goldstein'
--    WHEN 7 THEN 'Yonatan Perlman'
--    WHEN 8 THEN 'Shir Ben Ami'
--    WHEN 9 THEN 'Eitan Weiss'
--    WHEN 10 THEN 'Roni Shapiro'
--    WHEN 11 THEN 'Tom Adler'
--    WHEN 12 THEN 'Nitzan Barak'
--    WHEN 13 THEN 'Omer Stern'
--    WHEN 14 THEN 'Tal Morgenstern'
--    WHEN 15 THEN 'Lior Greenberg'
--    WHEN 16 THEN 'Hila Neeman'
--    WHEN 17 THEN 'Yuval Segal'
--    WHEN 18 THEN 'Dana Blum'
--    WHEN 19 THEN 'Itay Koren'
--    WHEN 20 THEN 'Michal Aharoni'
--    WHEN 21 THEN 'Alon Peled'
--    WHEN 22 THEN 'Tamar Avital'
--    WHEN 23 THEN 'Gil Naveh'
--    WHEN 24 THEN 'Yaara Cohen'
--    WHEN 25 THEN 'Ron Levy'
--    WHEN 26 THEN 'Eden Gross'
--    WHEN 27 THEN 'Shai Rubin'
--    WHEN 28 THEN 'Gal Mendel'
--    WHEN 29 THEN 'Ori Kaplan'
--    WHEN 30 THEN 'Noga Bernstein'
--END;
UPDATE Users
SET Address = CASE VolunteerID
    WHEN 1 THEN '12 Herzl Street, Tel Aviv'
    WHEN 2 THEN '45 Dizengoff Street, Tel Aviv'
    WHEN 3 THEN '8 Ben Gurion Blvd, Ramat Gan'
    WHEN 4 THEN '22 Weizmann Street, Kfar Saba'
    WHEN 5 THEN '5 Rothschild Blvd, Tel Aviv'
    WHEN 6 THEN '17 Bialik Street, Holon'
    WHEN 7 THEN '30 Jabotinsky Street, Petah Tikva'
    WHEN 8 THEN '14 Hillel Street, Jerusalem'
    WHEN 9 THEN '9 Arlozorov Street, Tel Aviv'
    WHEN 10 THEN '3 HaNasi Street, Herzliya'
    WHEN 11 THEN '28 King George Street, Tel Aviv'
    WHEN 12 THEN '11 HaPalmach Street, Be’er Sheva'
    WHEN 13 THEN '6 Sokolov Street, Ramat Hasharon'
    WHEN 14 THEN '19 Allenby Street, Tel Aviv'
    WHEN 15 THEN '25 Kaplan Street, Tel Aviv'
    WHEN 16 THEN '10 Begin Blvd, Jerusalem'
    WHEN 17 THEN '7 Ben Yehuda Street, Tel Aviv'
    WHEN 18 THEN '33 Hagdud Haivri Street, Haifa'
    WHEN 19 THEN '21 Trumpeldor Street, Netanya'
    WHEN 20 THEN '16 Herzl Street, Rehovot'
    WHEN 21 THEN '4 HaRav Kook Street, Jerusalem'
    WHEN 22 THEN '18 HaZait Street, Modi’in'
    WHEN 23 THEN '29 Derech HaYam, Ashdod'
    WHEN 24 THEN '13 Emek Refaim Street, Jerusalem'
    WHEN 25 THEN '2 Hovevei Zion Street, Rishon LeZion'
    WHEN 26 THEN '27 Smilansky Street, Rehovot'
    WHEN 27 THEN '35 Begin Street, Bat Yam'
    WHEN 28 THEN '9 Yehuda Halevi Street, Tel Aviv'
    WHEN 29 THEN '41 Balfour Street, Bat Yam'
    WHEN 30 THEN '6 HaAtzmaut Street, Ashkelon'
END;
