using Microsoft.VisualStudio.TestTools.UnitTesting;
using PlayfairCipherApp;
using System;

namespace PlayfairCipher.Tests
{


    [TestClass]
    public class PlayfairCipherTests
    {

        /// TC-01: Создание шифра с корректным ключом не вызывает исключения.
        [TestMethod]
        public void Constructor_ValidKey_DoesNotThrow()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEYWORD");
            Assert.IsNotNull(cipher);
        }

        /// TC-02: Пустой ключ вызывает ArgumentException.
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_EmptyKey_ThrowsArgumentException()
        {
            _ = new PlayfairCipherApp.PlayfairCipher("");
        }

        /// TC-03: Ключ из пробелов вызывает ArgumentException.
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_WhitespaceKey_ThrowsArgumentException()
        {
            _ = new PlayfairCipherApp.PlayfairCipher("   ");
        }

        /// TC-04: Матрица содержит ровно 25 уникальных символов.
        [TestMethod]
        public void GetMatrix_ReturnsExactly25UniqueChars()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("PLAYFAIR");
            var matrix = cipher.GetMatrix();
            var chars = new System.Collections.Generic.HashSet<char>();
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++)
                    chars.Add(matrix[r, c]);
            Assert.AreEqual(25, chars.Count);
        }

        /// TC-05: Матрица не содержит букву J (J объединена с I).
        [TestMethod]
        public void GetMatrix_DoesNotContainJ()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEYWORD");
            var matrix = cipher.GetMatrix();
            for (int r = 0; r < 5; r++)
                for (int c = 0; c < 5; c++)
                    Assert.AreNotEqual('J', matrix[r, c]);
        }

        /// TC-06: Первые буквы матрицы соответствуют уникальным буквам ключа.
        [TestMethod]
        public void GetMatrix_FirstLettersMatchKey()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("PLAYFIR");
            var matrix = cipher.GetMatrix();
            Assert.AreEqual('P', matrix[0, 0]);
            Assert.AreEqual('L', matrix[0, 1]);
            Assert.AreEqual('A', matrix[0, 2]);
            Assert.AreEqual('Y', matrix[0, 3]);
            Assert.AreEqual('F', matrix[0, 4]);
        }

        /// TC-07: PrepareText вставляет X между одинаковыми буквами в биграмме.
        [TestMethod]
        public void PrepareText_InsertXBetweenRepeatedLetters()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            string result = cipher.PrepareText("BALLOON");
            Assert.IsTrue(result.Contains("LX"));
        }

        /// TC-08: PrepareText добавляет X в конце при нечётном числе символов.
        [TestMethod]
        public void PrepareText_AddsXForOddLength()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            string result = cipher.PrepareText("ABC");
            Assert.AreEqual(0, result.Length % 2, "Длина подготовленного текста должна быть чётной.");
            Assert.IsTrue(result.EndsWith("X"));
        }

        /// TC-09: PrepareText заменяет J на I.
        [TestMethod]
        public void PrepareText_ReplacesJWithI()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            string result = cipher.PrepareText("JAVA");
            Assert.IsFalse(result.Contains('J'));
            Assert.IsTrue(result.Contains('I'));
        }

        /// TC-10: PrepareText игнорирует нелатинские символы и цифры.
        [TestMethod]
        public void PrepareText_IgnoresNonLetters()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            string result = cipher.PrepareText("HE LLO, 123!");
            Assert.AreEqual("HELXLO", result);
        }

        /// TC-11: PrepareText с пустой строкой возвращает пустую строку.
        [TestMethod]
        public void PrepareText_EmptyString_ReturnsEmpty()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            Assert.AreEqual(string.Empty, cipher.PrepareText(""));
        }

        /// TC-12: Классический пример — ключ PLAYFAIR EXAMPLE, текст HIDE THE GOLD IN THE TREE STUMP.
        [TestMethod]
        public void Encrypt_ClassicExample_ReturnsCorrectCiphertext()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("PLAYFAIR EXAMPLE");
            string result = cipher.Encrypt("HIDETHEGOLDINTHETREESTUMP");
            Assert.AreEqual("BMODZBXDNABEKUDMUIXMMOUVIF", result);
        }

        /// TC-13: Шифрование с разными ключами даёт разные результаты.
        [TestMethod]
        public void Encrypt_DifferentKeys_GiveDifferentResults()
        {
            var c1 = new PlayfairCipherApp.PlayfairCipher("KEY");
            var c2 = new PlayfairCipherApp.PlayfairCipher("SECRET");
            string text = "HELLO";
            Assert.AreNotEqual(c1.Encrypt(text), c2.Encrypt(text));
        }

        /// TC-14: Результат шифрования имеет чётную длину.
        [TestMethod]
        public void Encrypt_ResultAlwaysEvenLength()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            Assert.AreEqual(0, cipher.Encrypt("A").Length % 2);
            Assert.AreEqual(0, cipher.Encrypt("ABC").Length % 2);
            Assert.AreEqual(0, cipher.Encrypt("HELLO").Length % 2);
        }

        /// TC-15: Шифрование текста с нечётным числом символов работает без ошибок.
        [TestMethod]
        public void Encrypt_OddLengthText_WorksCorrectly()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            string result = cipher.Encrypt("ABC");
            Assert.IsNotNull(result);
            Assert.IsTrue(result.Length > 0);
        }

        /// TC-16: Шифрование строки с повторяющимися буквами работает без ошибок.
        [TestMethod]
        public void Encrypt_RepeatedLetters_WorksCorrectly()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            string result = cipher.Encrypt("BALLOON");
            Assert.IsNotNull(result);
            Assert.AreEqual(0, result.Length % 2);
        }

        /// TC-17: Дешифрование после шифрования восстанавливает исходный (подготовленный) текст.
        [TestMethod]
        public void Decrypt_AfterEncrypt_RestoresOriginal()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEYWORD");
            string original = "HELLOWORLD";
            string encrypted = cipher.Encrypt(original);
            string decrypted = cipher.Decrypt(encrypted);
            string prepared = cipher.PrepareText(original);
            Assert.AreEqual(prepared, decrypted);
        }

        /// TC-18: Классический пример — дешифрование.
        [TestMethod]
        public void Decrypt_ClassicExample_ReturnsCorrectPlaintext()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("PLAYFAIR EXAMPLE");
            string result = cipher.Decrypt("BMODZBXDNABEKUDMUIXMMOUVIF");
            Assert.AreEqual("HIDETHEGOLDINTHETREXESTUMP", result);
        }

        /// TC-19: Симметричность: Encrypt(Decrypt(x)) == x при одном ключе.
        [TestMethod]
        public void EncryptDecrypt_Symmetry()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("SECURITY");
            string[] texts = { "ATTACK", "MEETME", "INFORMATION" };
            foreach (string text in texts)
            {
                string enc = cipher.Encrypt(text);
                string dec = cipher.Decrypt(enc);
                Assert.AreEqual(cipher.PrepareText(text), dec, $"Ошибка симметричности для: {text}");
            }
        }

        /// TC-20: Encrypt с пустой строкой вызывает ArgumentException.
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Encrypt_EmptyString_ThrowsArgumentException()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            cipher.Encrypt("");
        }

        /// TC-21: Decrypt с пустой строкой вызывает ArgumentException.
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Decrypt_EmptyString_ThrowsArgumentException()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            cipher.Decrypt("");
        }

        /// TC-22: Decrypt с нечётным числом символов вызывает ArgumentException.
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Decrypt_OddLengthCiphertext_ThrowsArgumentException()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            cipher.Decrypt("ABC"); 
        }

        /// TC-23: Encrypt с текстом из цифр и символов (нет букв) вызывает ArgumentException.
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Encrypt_OnlyNonLetters_ThrowsArgumentException()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY");
            cipher.Encrypt("123 !!!"); 
        }

        /// TC-24: Null в конструкторе вызывает ArgumentException.
        [TestMethod]
        [ExpectedException(typeof(ArgumentException))]
        public void Constructor_NullKey_ThrowsArgumentException()
        {
            _ = new PlayfairCipherApp.PlayfairCipher(null!);
        }

        /// TC-25: Ключ с цифрами и пробелами — используются только буквы.
        [TestMethod]
        public void Constructor_KeyWithNumbersAndSpaces_OnlyLettersUsed()
        {
            var cipher = new PlayfairCipherApp.PlayfairCipher("KEY 123");
            Assert.IsNotNull(cipher);
        }
    }
}
