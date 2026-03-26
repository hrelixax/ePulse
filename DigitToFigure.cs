using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SpecalistHospitalSystem
{
    public class DigitToFigure
    {
        int no1;
        int no2;
        int temp;
        int len;
        StringBuilder str;

        public DigitToFigure(int n)
        {
            no1 = n;
        }
        private string GetElevenSeries(int n)
        {
            switch (n)
            {
                case 10: return " Ten";
                case 11: return " Eleven";
                case 12: return " Twelve";
                case 13: return " Thriteen";
                case 14: return " Fourteen";
                case 15: return " Fifteen";
                case 16: return " Sixteen";
                case 17: return " Seventeen";
                case 18: return " Eighteen";
                case 19: return " Nighteen";
                default: return "";
            }
        }

        private string GetTenSeries(int n)
        {
            switch (n)
            {
                case 2: return " Twenty";
                case 3: return " Thirty";
                case 4: return " Forty";
                case 5: return " Fifty";
                case 6: return " Sixty";
                case 7: return " Seventy";
                case 8: return " Eighty";
                case 9: return " Ninty";
                default: return "";
            }
        }

        private string GetSingleDigit(int n)
        {
            switch (n)
            {
                case 1: return " One";
                case 2: return " Two";
                case 3: return " Three";
                case 4: return " Four";
                case 5: return " Five";
                case 6: return " Six";
                case 7: return " Seven";
                case 8: return " Eight";
                case 9: return " Nine";
                default: return "";
            }
        }

        private string GetPosVal(int n)
        {
            switch (n)
            {
                case 3: return " Hundred";//hundred
                case 4: return " Thousand";//thousand
                case 6: return " Lakh";//lakh
                default: return "";
            }
        }
        override public string ToString()
        {
            no2 = 0;
            str = new StringBuilder();

            if ((no1 > 0) && ((len = no1.ToString().Length) < 8))
            {
                while (no1 > 0)
                {
                    no2 = (no2 * 10) + no1 % 10;
                    no1 = no1 / 10;
                }

                while (no2 > 0)
                {
                    temp = 0;
                    temp = no2 % 10;
                    no2 = no2 / 10;

                    if (len == 2 || len == 5 || len == 7)
                    {
                        if (temp == 1)
                        {
                            temp = (temp * 10) + (no2 % 10);
                            if (GetElevenSeries(temp) != "")
                                str.Append(GetElevenSeries(temp));
                            no2 = no2 / 10;
                            len--;
                        }
                        else
                        {
                            if (GetTenSeries(temp) != "")
                                str.Append(GetTenSeries(temp));
                            //no2 = no2 / 10;
                            len--;

                            if (GetSingleDigit(no2 % 10) != "")
                                str.Append(GetSingleDigit(no2 % 10));
                            no2 = no2 / 10;
                            //len--;
                            temp = (temp * 10) + (no2 % 10);
                        }
                    }
                    else
                    {
                        if (GetSingleDigit(temp) != "")
                            str.Append(GetSingleDigit(temp));
                    }

                    //Check for lakh 0 thousand 07.11.2009
                    if ((GetPosVal(len) != "") && (temp > 0))
                    {
                        if (str.ToString().EndsWith("Hundred") || str.ToString().EndsWith("Thousand") || str.ToString().EndsWith("Lakh"))
                        {
                            //str.Append(GetPosVal(len));
                            str.Append(" ");
                        }
                        else
                        {
                            str.Append(GetPosVal(len));
                        }
                    }

                    len--;
                }

                return str.ToString()+" Only";
            }
            else
            {
                return "";
            }

        }

    }
}
