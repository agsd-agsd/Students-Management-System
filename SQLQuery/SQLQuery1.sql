create database student_manage;
go

use student_manage;
go

-- 创建管理员表
create table tb_admin(
--primary key的意思是主键。
--主键是唯一标识每一行数据的字段。
--主键里的值不能重复，也绝对不能为空。
--有了主键，数据库就可以快速准确地找到某一行。
	username varchar(20) primary key,--用户名
	password varchar(20) --密码
)
go

--插入一条管理员信息，用户名和密码都是 '1'。
insert into tb_admin (username,password) values('1','1');
go

create table tb_student(
	sno varchar(20) primary key,      -- 学号
	password varchar(20),             -- 密码
	name varchar(20),                 -- 姓名
	tele varchar(11),                 -- 电话
	enterdate date,                   -- 入学时间
	age int,                          -- 年龄
	gender varchar(1),                -- 性别 （m=男，w=女），通常用下拉框选择
	address varchar(100),             -- 户籍地址，表示多行输入框
    clazzno varchar(100)              -- 班级
)
go
-- 插入学生信息
insert into tb_student values('2024001','123','吕布','15555555555','2024-09-13',19,'m','广东深圳xxx','计算2313');
insert into tb_student values('2024002','123','张飞','15555555555','2024-09-13',20,'m','北京xxx','计算2313');
insert into tb_student values('2024003','123','貂蝉','15666555555','2024-09-13',19,'w','福建福州xxx','计算2314');

