#nullable disable
#pragma warning disable

using System;
using System.Collections;
using System.Collections.Generic;

namespace Quire.DOE;

public partial class Utils
{
    public Utils()
    {
        m_alphbetMap = new SortedDictionary<string, int>();
        m_ialphbetMap = new SortedDictionary<int, string>();
        m_alphbetMap["A"] = 0;
        m_ialphbetMap[0] = "A";
        m_alphbetMap["B"] = 1;
        m_ialphbetMap[1] = "B";
        m_alphbetMap["C"] = 2;
        m_ialphbetMap[2] = "C";
        m_alphbetMap["D"] = 3;
        m_ialphbetMap[3] = "D";
        m_alphbetMap["E"] = 4;
        m_ialphbetMap[4] = "E";
        m_alphbetMap["F"] = 5;
        m_ialphbetMap[5] = "F";
        m_alphbetMap["G"] = 6;
        m_ialphbetMap[6] = "G";
        m_alphbetMap["H"] = 7;
        m_ialphbetMap[7] = "H";
        m_alphbetMap["I"] = 8;
        m_ialphbetMap[8] = "I";
        m_alphbetMap["J"] = 9;
        m_ialphbetMap[9] = "J";
        m_alphbetMap["K"] = 10;
        m_ialphbetMap[10] = "K";
        m_alphbetMap["L"] = 11;
        m_ialphbetMap[11] = "L";
        m_alphbetMap["M"] = 12;
        m_ialphbetMap[12] = "M";
        m_alphbetMap["N"] = 13;
        m_ialphbetMap[13] = "N";
        m_alphbetMap["O"] = 14;
        m_ialphbetMap[14] = "O";
        m_alphbetMap["P"] = 15;
        m_ialphbetMap[15] = "P";
        m_alphbetMap["Q"] = 16;
        m_ialphbetMap[16] = "Q";
        m_alphbetMap["R"] = 17;
        m_ialphbetMap[17] = "R";
        m_alphbetMap["S"] = 18;
        m_ialphbetMap[18] = "S";
        m_alphbetMap["T"] = 19;
        m_ialphbetMap[19] = "T";
        m_alphbetMap["U"] = 20;
        m_ialphbetMap[20] = "U";
        m_alphbetMap["V"] = 21;
        m_ialphbetMap[21] = "V";
        m_alphbetMap["W"] = 22;
        m_ialphbetMap[22] = "W";
        m_alphbetMap["X"] = 23;
        m_ialphbetMap[23] = "X";
        m_alphbetMap["Y"] = 24;
        m_ialphbetMap[24] = "Y";
        m_alphbetMap["Z"] = 25;
        m_ialphbetMap[25] = "Z";
        m_alphbetMap["A1"] = 26;
        m_ialphbetMap[26] = "A1";
        m_alphbetMap["B1"] = 27;
        m_ialphbetMap[27] = "B1";
        m_alphbetMap["C1"] = 28;
        m_ialphbetMap[28] = "C1";
        m_alphbetMap["D1"] = 29;
        m_ialphbetMap[29] = "D1";
        m_alphbetMap["E1"] = 30;
        m_ialphbetMap[30] = "E1";
        m_alphbetMap["F1"] = 31;
        m_ialphbetMap[31] = "F1";
        m_alphbetMap["G1"] = 32;
        m_ialphbetMap[32] = "G1";
        m_alphbetMap["H1"] = 33;
        m_ialphbetMap[33] = "H1";
        m_alphbetMap["I1"] = 34;
        m_ialphbetMap[34] = "I1";
        m_alphbetMap["J1"] = 35;
        m_ialphbetMap[35] = "J1";
        m_alphbetMap["K1"] = 36;
        m_ialphbetMap[36] = "K1";
        m_alphbetMap["L1"] = 37;
        m_ialphbetMap[37] = "L1";
        m_alphbetMap["M1"] = 38;
        m_ialphbetMap[38] = "M1";
        m_alphbetMap["N1"] = 39;
        m_ialphbetMap[39] = "N1";
        m_alphbetMap["O1"] = 40;
        m_ialphbetMap[40] = "O1";
        m_alphbetMap["P1"] = 41;
        m_ialphbetMap[41] = "P1";
        m_alphbetMap["Q1"] = 42;
        m_ialphbetMap[42] = "Q1";
        m_alphbetMap["R1"] = 43;
        m_ialphbetMap[43] = "R1";
        m_alphbetMap["S1"] = 44;
        m_ialphbetMap[44] = "S1";
        m_alphbetMap["T1"] = 45;
        m_ialphbetMap[45] = "T1";
        m_alphbetMap["U1"] = 46;
        m_ialphbetMap[46] = "U1";
        m_alphbetMap["V1"] = 47;
        m_ialphbetMap[47] = "V1";
        m_alphbetMap["W1"] = 48;
        m_ialphbetMap[48] = "W1";
        m_alphbetMap["X1"] = 49;
        m_ialphbetMap[49] = "X1";
        m_alphbetMap["Y1"] = 50;
        m_ialphbetMap[50] = "Y1";
        m_alphbetMap["Z1"] = 51;
        m_ialphbetMap[51] = "Z1";
        m_fractDefaults = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        SortedDictionary<int, Gens_level2> fractLevels;
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(4, new Gens_level2(new string[1] { "AB" }, 3));
        m_fractDefaults.Add(3, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(8, new Gens_level2(new string[1] { "ABC" }, 4));
        m_fractDefaults.Add(4, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(16, new Gens_level2(new string[1] { "ABCD" }, 5));
        fractLevels.Add(8, new Gens_level2(new string[2] { "AB", "AC" }, 3));
        m_fractDefaults.Add(5, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(32, new Gens_level2(new string[1] { "ABCDE" }, 6));
        fractLevels.Add(16, new Gens_level2(new string[2] { "ABC", "BCD" }, 4));
        fractLevels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "BC" }, 3));
        m_fractDefaults.Add(6, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(64, new Gens_level2(new string[1] { "ABCDEF" }, 7));
        fractLevels.Add(32, new Gens_level2(new string[2] { "ABCD", "ABDE" }, 4));
        fractLevels.Add(16, new Gens_level2(new string[3] { "ABC", "BCD", "ACD" }, 4));
        fractLevels.Add(8, new Gens_level2(new string[4] { "AB", "AC", "BC", "ABC" }, 3));
        m_fractDefaults.Add(7, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(128, new Gens_level2(new string[1] { "ABCDEFG" }, 8));
        fractLevels.Add(64, new Gens_level2(new string[2] { "ABCD", "ABEF" }, 5));
        fractLevels.Add(32, new Gens_level2(new string[3] { "ABC", "ABD", "BCDE" }, 4));
        fractLevels.Add(16, new Gens_level2(new string[4] { "BCD", "ACD", "ABC", "ABD" }, 4));
        m_fractDefaults.Add(8, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(128, new Gens_level2(new string[2] { "ACDFG", "BCEFG" }, 6));
        fractLevels.Add(64, new Gens_level2(new string[3] { "ABCD", "ACEF", "CDEF" }, 4));
        fractLevels.Add(32, new Gens_level2(new string[4] { "BCDE", "ACDE", "ABDE", "ABCE" }, 4));
        fractLevels.Add(16, new Gens_level2(new string[5] { "ABC", "BCD", "ACD", "ABD", "ABCD" }, 3));
        m_fractDefaults.Add(9, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(128, new Gens_level2(new string[3] { "ABCG", "BCDE", "ACDF" }, 5));
        fractLevels.Add(64, new Gens_level2(new string[4] { "BCDF", "ACDF", "ABDE", "ABCE" }, 4));
        fractLevels.Add(32, new Gens_level2(new string[5] { "ABCD", "ABCE", "ABDE", "ACDE", "BCDE" }, 4));
        fractLevels.Add(16, new Gens_level2(new string[6] { "ABC", "BCD", "ACD", "ABD", "ABCD", "AB" }, 3));
        m_fractDefaults.Add(10, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(128, new Gens_level2(new string[4] { "ABCG", "BCDE", "ACDF", "ABCDEFG" }, 5));
        fractLevels.Add(64, new Gens_level2(new string[5] { "CDE", "ABCD", "ABF", "BDEF", "ADEF" }, 4));
        fractLevels.Add(32, new Gens_level2(new string[6] { "ABC", "BCD", "CDE", "ACD", "ADE", "BDE" }, 4));
        fractLevels.Add(16, new Gens_level2(new string[7] { "ABC", "BCD", "ACD", "ABD", "ABCD", "AB", "AC" }, 3));
        m_fractDefaults.Add(11, fractLevels);
        fractLevels = new SortedDictionary<int, Gens_level2>();
        fractLevels.Add(128, new Gens_level2(new string[5] { "ACDG", "ABCD", "BCFG", "ABDEFG", "CDEF" }, 4));
        fractLevels.Add(64, new Gens_level2(new string[6] { "DEF", "ABC", "BCDE", "BCDF", "ABEF", "ACEF" }, 4));
        fractLevels.Add(32, new Gens_level2(new string[7] { "ACE", "ACD", "ABD", "ABE", "CDE", "ABCDE", "ADE" }, 4));
        fractLevels.Add(16, new Gens_level2(new string[8] { "ABC", "ABD", "ACD", "BCD", "ABCD", "AB", "AC", "AD" }, 3));
        m_fractDefaults.Add(12, fractLevels);
        m_blockDefaults = new SortedDictionary<int, SortedDictionary<int, SortedDictionary<int, Gens_level2>>>();
        SortedDictionary<int, Gens_level2> levels;
        SortedDictionary<int, SortedDictionary<int, Gens_level2>> blockLevels;
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AB" }, 3));
        blockLevels.Add(4, levels);
        m_blockDefaults.Add(2, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABC" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "AC" }, 3));
        blockLevels.Add(8, levels);
        m_blockDefaults.Add(3, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABCD" }, 5));
        levels.Add(4, new Gens_level2(new string[2] { "ABD", "ACD" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "BC", "CD" }, 3));
        blockLevels.Add(16, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AB" }, 3));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "AC" }, 3));
        blockLevels.Add(8, levels);
        m_blockDefaults.Add(4, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABCDE" }, 6));
        levels.Add(4, new Gens_level2(new string[2] { "ABC", "CDE" }, 4));
        levels.Add(8, new Gens_level2(new string[3] { "ABE", "BCE", "CDE" }, 3));
        levels.Add(16, new Gens_level2(new string[4] { "AB", "AC", "CD", "DE" }, 3));
        blockLevels.Add(32, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AB" }, 3));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "AC" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "AD" }, 3));
        blockLevels.Add(16, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "BC" }, 3));
        blockLevels.Add(8, levels);
        m_blockDefaults.Add(5, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABCDEF" }, 7));
        levels.Add(4, new Gens_level2(new string[2] { "ABCF", "CDEF" }, 5));
        levels.Add(8, new Gens_level2(new string[3] { "ACE", "ABEF", "ABCD" }, 4));
        levels.Add(16, new Gens_level2(new string[4] { "ABF", "ACF", "CDF", "DEF" }, 3));
        levels.Add(32, new Gens_level2(new string[5] { "AB", "BC", "CD", "DE", "EF" }, 3));
        blockLevels.Add(64, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABF" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "BC", "ABF" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AD", "BC", "ABF" }, 3));
        levels.Add(16, new Gens_level2(new string[4] { "AB", "BC", "CD", "DE" }, 3));
        blockLevels.Add(32, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ACD" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "AE", "ACD" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "BC", "BF" }, 3));
        blockLevels.Add(16, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "BE" }, 3));
        blockLevels.Add(8, levels);
        m_blockDefaults.Add(6, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABCDEFG" }, 8));
        levels.Add(4, new Gens_level2(new string[2] { "ABCFG", "CDEFG" }, 5));
        levels.Add(8, new Gens_level2(new string[3] { "ABC", "DEF", "AFG" }, 4));
        levels.Add(16, new Gens_level2(new string[4] { "ABCD", "EFG", "CDE", "ADG" }, 4));
        levels.Add(32, new Gens_level2(new string[5] { "ABG", "BCG", "CDG", "DEG", "EFG" }, 3));
        levels.Add(64, new Gens_level2(new string[6] { "AB", "BC", "CD", "DE", "EF", "FG" }, 3));
        blockLevels.Add(128, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "CDE" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "ACF", "CDE" }, 4));
        levels.Add(8, new Gens_level2(new string[3] { "ACF", "ADG", "CDE" }, 4));
        levels.Add(16, new Gens_level2(new string[4] { "AB", "AC", "EF", "EG" }, 3));
        blockLevels.Add(64, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "CDE" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "CF", "CDE" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AD", "CG" }, 3));
        blockLevels.Add(32, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABD" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "AC" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "AD" }, 3));
        blockLevels.Add(16, levels);
        m_blockDefaults.Add(7, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABCD" }, 5));
        levels.Add(4, new Gens_level2(new string[2] { "ABCD", "ABEF" }, 5));
        levels.Add(8, new Gens_level2(new string[3] { "ABCD", "ABEF", "BCEG" }, 5));
        levels.Add(16, new Gens_level2(new string[4] { "BF", "DE", "ABG", "AEH" }, 3));
        levels.Add(32, new Gens_level2(new string[5] { "AC", "BD", "BF", "DE", "AEH" }, 3));
        blockLevels.Add(128, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ACE" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "ACE", "BDF" }, 4));
        levels.Add(8, new Gens_level2(new string[3] { "BC", "FH", "BDF" }, 3));
        levels.Add(16, new Gens_level2(new string[4] { "BC", "DE", "FH", "BDF" }, 3));
        blockLevels.Add(64, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABE" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "EH", "ABE" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "BD" }, 3));
        blockLevels.Add(32, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AB" }, 3));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "AC" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "AD" }, 3));
        blockLevels.Add(16, levels);
        m_blockDefaults.Add(8, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "CDEJ" }, 5));
        levels.Add(4, new Gens_level2(new string[2] { "ABFJ", "CDEJ" }, 5));
        levels.Add(8, new Gens_level2(new string[3] { "ACF", "AHJ", "BCJ" }, 4));
        levels.Add(16, new Gens_level2(new string[4] { "AE", "CG", "BCJ", "BDE" }, 3));
        blockLevels.Add(128, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "BCE" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "ABF", "ACJ" }, 4));
        levels.Add(8, new Gens_level2(new string[3] { "AD", "AH", "BDE" }, 3));
        levels.Add(16, new Gens_level2(new string[4] { "AC", "AD", "AJ", "BF" }, 3));
        blockLevels.Add(64, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AEF" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "CD" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "CD" }, 3));
        blockLevels.Add(32, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AB" }, 3));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "AC" }, 3));
        blockLevels.Add(16, levels);
        m_blockDefaults.Add(9, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ADG" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "ADG", "BDF" }, 4));
        levels.Add(8, new Gens_level2(new string[3] { "AEH", "AGK", "CDH" }, 4));
        levels.Add(16, new Gens_level2(new string[4] { "BH", "EG", "JK", "ADG" }, 3));
        blockLevels.Add(128, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AGJ" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "CD", "AGJ" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AG", "CJ", "CK" }, 3));
        levels.Add(16, new Gens_level2(new string[4] { "AC", "AG", "CJ", "CK" }, 3));
        blockLevels.Add(64, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AB" }, 3));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "BC" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "AH" }, 3));
        blockLevels.Add(32, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AC" }, 3));
        levels.Add(4, new Gens_level2(new string[2] { "AD", "AG" }, 3));
        blockLevels.Add(16, levels);
        m_blockDefaults.Add(10, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ADJ" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "ADJ", "BFH" }, 4));
        levels.Add(8, new Gens_level2(new string[3] { "ADJ", "AHL", "BFH" }, 4));
        levels.Add(16, new Gens_level2(new string[4] { "BC", "DF", "GL", "BFH" }, 3));
        blockLevels.Add(128, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AHJ" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "FL", "AHJ" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "CD", "CE", "DL" }, 3));
        levels.Add(16, new Gens_level2(new string[4] { "AB", "AC", "AE", "AF" }, 3));
        blockLevels.Add(64, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABD" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "AK", "ABD" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "AD" }, 3));
        blockLevels.Add(32, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AD" }, 3));
        levels.Add(4, new Gens_level2(new string[2] { "AE", "AH" }, 3));
        blockLevels.Add(16, levels);
        m_blockDefaults.Add(11, blockLevels);
        blockLevels = new SortedDictionary<int, SortedDictionary<int, Gens_level2>>();
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ACF" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "BG", "BJ" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "BG", "BJ", "AGM" }, 3));
        levels.Add(16, new Gens_level2(new string[4] { "BG", "BJ", "FM", "AGM" }, 3));
        blockLevels.Add(128, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABM" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "AB", "AC" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "BM" }, 3));
        levels.Add(16, new Gens_level2(new string[4] { "AB", "AD", "BE", "BM" }, 3));
        blockLevels.Add(64, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "ABC" }, 4));
        levels.Add(4, new Gens_level2(new string[2] { "DG", "DH" }, 3));
        levels.Add(8, new Gens_level2(new string[3] { "AB", "AC", "AD" }, 3));
        blockLevels.Add(32, levels);
        levels = new SortedDictionary<int, Gens_level2>();
        levels.Add(2, new Gens_level2(new string[1] { "AG" }, 3));
        levels.Add(4, new Gens_level2(new string[2] { "AF", "AG" }, 3));
        blockLevels.Add(16, levels);
        m_blockDefaults.Add(12, blockLevels);
    }

    public partial class Gens_level2
    {
        public string[] m_gens;

        public int m_resl;

        public Gens_level2(string[] gens, int resl)
        {
            m_gens = gens;
            m_resl = resl;
        }
    }

    public partial class StringComparer : IComparer<string>
    {
        public int Compare(string x, string y)
        {
            if (x == null && y == null)
            {
                return 0;
            }
            if (x == null)
            {
                return -1;
            }
            if (y == null)
            {
                return 1;
            }
            if (x.Equals(string.Empty) && y.Equals(string.Empty))
            {
                return 0;
            }
            if (x.Equals(string.Empty))
            {
                return -1;
            }
            if (y.Equals(string.Empty))
            {
                return 1;
            }
            if (x.Length > y.Length)
            {
                return 1;
            }
            if (x.Length < y.Length)
            {
                return -1;
            }
            return string.Compare(x, y);
        }
    }

    private SortedDictionary<string, int> m_alphbetMap;

    private SortedDictionary<int, string> m_ialphbetMap;

    private SortedDictionary<int, SortedDictionary<int, Gens_level2>> m_fractDefaults;

    private SortedDictionary<int, SortedDictionary<int, SortedDictionary<int, Gens_level2>>> m_blockDefaults;

    public SortedDictionary<string, int> charMap => m_alphbetMap;

    public SortedDictionary<int, string> icharMap => m_ialphbetMap;

    public SortedDictionary<int, SortedDictionary<int, Gens_level2>> fractDefaults => m_fractDefaults;

    public SortedDictionary<int, SortedDictionary<int, SortedDictionary<int, Gens_level2>>> blockDefaults => m_blockDefaults;

    private static int recProduct(int n, int len)
    {
        if (1 < len)
        {
            int num = len >> 1;
            return recProduct(n, num) * recProduct(n + num, len - num);
        }
        return n;
    }

    public static int factorial(int n)
    {
        if (n == 0)
        {
            return 1;
        }
        return recProduct(1, n);
    }

    public static int combination(int n, int k)
    {
        if (k <= 0 || k > n)
        {
            throw new ArgumentOutOfRangeException("k");
        }
        return factorial(n) / (factorial(n - k) * factorial(k));
    }

    public bool getGenIndices(string gen, out int[] findx)
    {
        IEnumerator enumerator = gen.GetEnumerator();
        int num = 0;
        findx = new int[gen.Length];
        enumerator.Reset();
        while (enumerator.MoveNext())
        {
            string key = ((char)enumerator.Current).ToString();
            if (!m_alphbetMap.TryGetValue(key, out findx[num++]))
            {
                return false;
            }
        }
        return true;
    }

    public bool getGenIndices(string[] gen, out int[] findx)
    {
        IEnumerator enumerator = gen.GetEnumerator();
        int num = 0;
        findx = new int[gen.Length];
        enumerator.Reset();
        while (enumerator.MoveNext())
        {
            string key = (string)enumerator.Current;
            if (!m_alphbetMap.TryGetValue(key, out findx[num++]))
            {
                return false;
            }
        }
        return true;
    }

    public bool getGenName(int[] findx, out string gen)
    {
        gen = "";
        for (int i = 0; i < findx.Length; i++)
        {
            if (!m_ialphbetMap.TryGetValue(findx[i], out var value))
            {
                return false;
            }
            gen += value;
        }
        return true;
    }

    public string getName(string[] gen)
    {
        IEnumerator enumerator = gen.GetEnumerator();
        string text = "";
        enumerator.Reset();
        while (enumerator.MoveNext())
        {
            text += (string)enumerator.Current;
        }
        return text;
    }

    public bool verifyGens(int nfacts, string[] gens)
    {
        for (int i = 0; i < gens.Length; i++)
        {
            if (!getGenIndices(gens[i], out var findx))
            {
                return false;
            }
            for (int j = 0; j < findx.Length; j++)
            {
                if (findx[j] >= nfacts)
                {
                    return false;
                }
            }
        }
        return true;
    }

    public bool verifyUniqueGens(int nfacts, string[] gens)
    {
        Array array = Array.CreateInstance(typeof(int[]), gens.Length);
        for (int i = 0; i < gens.Length; i++)
        {
            if (!getGenIndices(gens[i], out var findx))
            {
                return false;
            }
            for (int j = 0; j < findx.Length; j++)
            {
                if (findx[j] >= nfacts)
                {
                    return false;
                }
            }
            Array.Sort(findx);
            array.SetValue(findx, i);
        }
        for (int k = 0; k < gens.Length - 1; k++)
        {
            int[] indices = array.GetValue(k) as int[];
            for (int l = k + 1; l < gens.Length; l++)
            {
                int[] otherValues = array.GetValue(l) as int[];
                if (indices.Length != otherValues.Length)
                {
                    continue;
                }
                bool flag = true;
                for (int m = 0; m < indices.Length; m++)
                {
                    if (indices[m] != otherValues[m])
                    {
                        flag = false;
                        break;
                    }
                }
                if (flag)
                {
                    return false;
                }
            }
        }
        return true;
    }
}
