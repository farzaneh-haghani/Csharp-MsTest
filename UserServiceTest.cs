namespace UserServiceTest
{
    [TestClass]
    public sealed class UserServiceTest
    {
        [TestMethod]
        public void User_Registration_NullUsername_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.RegisterUser((string)null!, "ValidPass1!","manager"));
        }

        [TestMethod]
        public void User_Registration_EmptyUsername_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.RegisterUser("   ", "ValidPass1!","manager"));
        }

        [TestMethod]
        public void User_Registration_PasswordWithoutNumber_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.RegisterUser("user1", "abcdefg", "manager"));
        }

        [TestMethod]
        public void User_Registration_PasswordWithoutSpecialCharacter_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.RegisterUser("user1", "abcde1g", "manager"));
        }

        [TestMethod]
        public void User_Registration_WrongRole_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.RegisterUser("user1", "abcdef1!", "student"));
        }

        [TestMethod]
        public void User_Registration_SuccessfullyRegister_UsernameAdded()
        {
            var userService = new UserService();
            userService.RegisterUser("user1", "abcdef1!", "manager");

            Assert.IsTrue(userService.users.ContainsKey("user1"));
            var result = userService.users["user1"];

            Assert.AreEqual("user1", result.Username);
            Assert.AreEqual("abcdef1!", result.Password);
            Assert.AreEqual("manager", result.Role);
        }

        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void User_Registration_PasswordLengthLessThan8_throwException()
        {
            var userService = new UserService();
            userService.RegisterUser("user1", "1234567", "manager");
        }

        [TestMethod]
        public void User_Login_NullUsername_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.LoginUser((string)null!, "ValidPass1!"));
        }

        [TestMethod]
        public void User_Login_EmptyUsername_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.LoginUser("   ", "ValidPass1!"));
        }

        [TestMethod]
        public void User_Login_NotRegister_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.LoginUser("user2", "abcdef1!"));
        }

        [TestMethod]
        public void User_Login_SuccessfullyLogin_true()
        {
            var userService = new UserService();
            userService.RegisterUser("user2", "5shdgshd#", "trainer");
            Assert.AreEqual(userService.LoginUser("user2", "5shdgshd#"), true);
        }

        [TestMethod]
        public void User_Login_RegisteredButPasswordWrong_false()
        {
            var userService = new UserService();
            userService.RegisterUser("user2", "5shdgshd#", "trainer");
            Assert.AreEqual(userService.LoginUser("user2", "$hghjsga&"), false);
        }

        [TestMethod]
        public void User_HasAccess_NullUsername_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.HasAccess((string)null!, "manager"));
        }

        [TestMethod]
        public void User_HasAccess_EmptyUsername_throwException()
        {
            var userService = new UserService();
            Assert.ThrowsException<ArgumentException>(() => userService.HasAccess("   ", "manager"));
        }

        [TestMethod]
        public void User_HasAccess_RoleMatched_true()
        {
            var userService = new UserService();
            userService.RegisterUser("user2", "5shdgshd#", "trainer");
            Assert.AreEqual(userService.HasAccess("user2", "trainer"), true);
        }

        [TestMethod]
        public void User_HasAccess_RoleNotMatched_false()
        {
            var userService = new UserService();
            userService.RegisterUser("user2", "5shdgshd#", "trainer");
            Assert.AreEqual(userService.HasAccess("user2", "manager"), false);
        }
    }
}
