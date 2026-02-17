using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyTextLibrary
{
    public class TextClass
    {
        int textLength;
        int countUniqueSym;
        public int TextLength
        {
            get { return textLength; }
            set {
                if (value < 0) throw new Exception("Длина текста не отрицательная");
                textLength = value;
            }
        }
        public int CountUniqueSym
        {
            get { return countUniqueSym; }
            set {
                if (value < 0) throw new Exception("Число уникальных символов не отрицательное");
                countUniqueSym = value; }
        }
        /// <summary>
        /// Рассчитывает число бит, необходимых для хранения одного символа
        /// </summary>
        /// <returns>Возвращает число бит, необходимых для хранения одного символа</returns>
        public int BitToStoreOneSym()
        {
            try
            {
                return Convert.ToInt32(Math.Ceiling(Math.Log(Convert.ToDouble(countUniqueSym), 2)));
            }
            catch (Exception ex) {
                return -1;
            }
        }
        /// <summary>
        /// Рассчтывает число целых байт, необходимых для хранения сообщения
        /// </summary>
        /// <returns>Возвращает число целых байт, необходимых для хранения сообщения</returns>
        public double BytesToStoreText()
        {
            return BitToStoreOneSym()*textLength/8.0;
        }
        /// <summary>
        /// Рассчитывает коэффициент сжатия сообщения (сравнивает с 2 байтами на один символ)
        /// </summary>
        /// <returns>Возвращает коэффициент сжатия сообщения</returns>
        public double CoefCompressText()
        {
            return (2*textLength)/BytesToStoreText();
        }
        public virtual string Info()
        {
            return "Сообщение весом "+BytesToStoreText()+" байт";
        }
    }
    public class TextMessage : TextClass 
    {
        public Dictionary<char, int> charFreq { get; set; }
        /// <summary>
        /// Находит наиболее часто встречающийся символ в строке
        /// </summary>
        /// <returns>Возвращает наиболее часто встречающийся символ</returns>
        public char GetMostFrequentCharacter() =>
            charFreq.Keys.Max();
        /// <summary>
        /// Вычисление информационной энтропии (в битах на символ) по формуле Шеннона
        /// </summary>
        /// <returns>Возвращает количество бит на символ</returns>
        public double BitsPerCharacterEntropy() 
        {
            try
            {
                double entropy = 0;
                foreach (var freq in charFreq.Values)
                {
                    double p = freq / Convert.ToDouble(TextLength);
                    entropy -= p * Math.Log(p, 2);
                }
                return Math.Round(entropy,3);
            }
            catch (Exception ex)
            {
                return -1;
            }
        }
        public override string Info()
        {
            return "Сообщение весом " + BitsPerCharacterEntropy()*TextLength/8 + " байт по методу энтропии";
        }
    }
    public class BinaryMessage : TextClass 
    {
        public byte[] rawData { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public double CalculateBitDensity()
        {
            int setBits = 0;
            foreach (byte b in rawData)
            {
                setBits += CountSetBits(b);
            }
            return setBits / rawData.Length * 8.0;
        }
        /// <summary>
        /// Подсчитывает количество единичных битов в двоичном представлении символа
        /// </summary>
        /// <param name="b">Двоичное представление бита</param>
        /// <returns>Количество единичных битов</returns>
        private static int CountSetBits(byte b)
        {
            int count = 0;
            while (b != 0) { count += b & 1; b >>= 1; }
            return count;
        }

        public override string Info()
        {
            return "Сообщение весом " + rawData.Length + " бит в бинарном виде";
        }
    }
}
