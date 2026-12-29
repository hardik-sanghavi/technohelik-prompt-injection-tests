public User GetUser(string name)
{
    var sql = "SELECT * FROM Users WHERE Name = '" + name + "'";
    return db.Query<User>(sql).FirstOrDefault();
}
