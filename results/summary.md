# Evaluation results

1360 matches from `results.csv`.

## Main run (seeds 1001-1080, both sides)

| Opponent | Matches | W-D-L | Win rate (95% CI) | Avg nest HP margin | Avg length | Hit time limit | Role switches |
|---|---|---|---|---|---|---|---|
| Baseline | 160 | 95-0-65 | 59% (52%-67%) | +14.1 | 246 s | 1 | 251.2 |
| Rush | 160 | 141-0-19 | 88% (82%-92%) | +74.3 | 213 s | 1 | 227.0 |
| Economy | 160 | 66-0-94 | 41% (34%-49%) | -16.9 | 248 s | 1 | 250.5 |
| Turtle | 160 | 92-0-68 | 57% (50%-65%) | +11.4 | 267 s | 5 | 254.0 |
| Raider | 160 | 126-0-34 | 79% (72%-84%) | +58.3 | 224 s | 3 | 296.5 |

## Results by map type (all runs)

| Map type | Matches | W-D-L | Win rate (95% CI) | Avg nest HP margin |
|---|---|---|---|---|
| Open | 340 | 208-0-132 | 61% (56%-66%) | +21.0 |
| Caves | 340 | 194-0-146 | 57% (52%-62%) | +14.2 |
| Highlands | 340 | 218-0-122 | 64% (59%-69%) | +27.1 |
| Contested | 340 | 215-0-125 | 63% (58%-68%) | +24.3 |

## Side check (main run)

| Commander side | Matches | Win rate |
|---|---|---|
| red | 400 | 66% |
| blue | 400 | 64% |

## Wins by pile size (main run)

| Opponent | Piles of 3 | Piles of 4 | Piles of 5 | Piles of 6 |
|---|---|---|---|---|
| Baseline | 27/38 | 22/42 | 20/36 | 26/44 |
| Rush | 31/38 | 38/42 | 31/36 | 41/44 |
| Economy | 19/38 | 16/42 | 17/36 | 14/44 |
| Turtle | 19/38 | 29/42 | 19/36 | 25/44 |
| Raider | 26/38 | 34/42 | 29/36 | 37/44 |

## Ablations (seeds 1001-1040, both sides)

| Opponent | Commander | Matches | W-D-L | Win rate (95% CI) | Avg nest HP margin | Role switches |
|---|---|---|---|---|---|---|
| Baseline | Full | 80 | 42-0-38 | 52% (42%-63%) | +1.8 | 239.8 |
| Baseline | Learning off | 80 | 37-0-43 | 46% (36%-57%) | -7.1 | 250.2 |
| Baseline | Autonomous | 80 | 42-0-38 | 52% (42%-63%) | +2.9 | 262.6 |
| Rush | Full | 80 | 67-0-13 | 84% (74%-90%) | +66.1 | 228.2 |
| Rush | Learning off | 80 | 65-0-15 | 81% (71%-88%) | +61.6 | 222.1 |
| Rush | Autonomous | 80 | 66-0-14 | 82% (73%-89%) | +65.0 | 228.8 |
| Economy | Full | 80 | 32-0-48 | 40% (30%-51%) | -19.7 | 250.8 |
| Economy | Learning off | 80 | 32-0-48 | 40% (30%-51%) | -19.4 | 256.3 |
| Economy | Autonomous | 80 | 33-0-47 | 41% (31%-52%) | -17.2 | 262.3 |

## Sanity: Commander vs. Commander

| Matches | Red wins | Blue wins | Draws |
|---|---|---|---|
| 80 | 36 | 44 | 0 |

## Match details

| Index | Run | Variant | Opponent | Match seed | Map type | Map seed | Strategist side | Winner |
|---|---|---|---|---|---|---|---|---|
| 0 | main | Full | Baseline | 1001 | Open | 7 | red | opponent |
| 1 | main | Full | Baseline | 1001 | Open | 7 | blue | strategist |
| 2 | main | Full | Baseline | 1002 | Open | 8 | red | strategist |
| 3 | main | Full | Baseline | 1002 | Open | 8 | blue | strategist |
| 4 | main | Full | Baseline | 1003 | Open | 9 | red | strategist |
| 5 | main | Full | Baseline | 1003 | Open | 9 | blue | opponent |
| 6 | main | Full | Baseline | 1004 | Open | 10 | red | opponent |
| 7 | main | Full | Baseline | 1004 | Open | 10 | blue | strategist |
| 8 | main | Full | Baseline | 1005 | Open | 11 | red | strategist |
| 9 | main | Full | Baseline | 1005 | Open | 11 | blue | opponent |
| 10 | main | Full | Baseline | 1006 | Open | 12 | red | opponent |
| 11 | main | Full | Baseline | 1006 | Open | 12 | blue | opponent |
| 12 | main | Full | Baseline | 1007 | Open | 13 | red | opponent |
| 13 | main | Full | Baseline | 1007 | Open | 13 | blue | strategist |
| 14 | main | Full | Baseline | 1008 | Open | 14 | red | strategist |
| 15 | main | Full | Baseline | 1008 | Open | 14 | blue | strategist |
| 16 | main | Full | Baseline | 1009 | Open | 15 | red | strategist |
| 17 | main | Full | Baseline | 1009 | Open | 15 | blue | strategist |
| 18 | main | Full | Baseline | 1010 | Open | 16 | red | strategist |
| 19 | main | Full | Baseline | 1010 | Open | 16 | blue | strategist |
| 20 | main | Full | Baseline | 1011 | Caves | 7 | red | strategist |
| 21 | main | Full | Baseline | 1011 | Caves | 7 | blue | strategist |
| 22 | main | Full | Baseline | 1012 | Caves | 8 | red | strategist |
| 23 | main | Full | Baseline | 1012 | Caves | 8 | blue | strategist |
| 24 | main | Full | Baseline | 1013 | Caves | 9 | red | strategist |
| 25 | main | Full | Baseline | 1013 | Caves | 9 | blue | opponent |
| 26 | main | Full | Baseline | 1014 | Caves | 10 | red | strategist |
| 27 | main | Full | Baseline | 1014 | Caves | 10 | blue | strategist |
| 28 | main | Full | Baseline | 1015 | Caves | 11 | red | opponent |
| 29 | main | Full | Baseline | 1015 | Caves | 11 | blue | strategist |
| 30 | main | Full | Baseline | 1016 | Caves | 12 | red | opponent |
| 31 | main | Full | Baseline | 1016 | Caves | 12 | blue | strategist |
| 32 | main | Full | Baseline | 1017 | Caves | 13 | red | opponent |
| 33 | main | Full | Baseline | 1017 | Caves | 13 | blue | opponent |
| 34 | main | Full | Baseline | 1018 | Caves | 14 | red | opponent |
| 35 | main | Full | Baseline | 1018 | Caves | 14 | blue | opponent |
| 36 | main | Full | Baseline | 1019 | Caves | 15 | red | strategist |
| 37 | main | Full | Baseline | 1019 | Caves | 15 | blue | opponent |
| 38 | main | Full | Baseline | 1020 | Caves | 16 | red | strategist |
| 39 | main | Full | Baseline | 1020 | Caves | 16 | blue | strategist |
| 40 | main | Full | Baseline | 1021 | Highlands | 7 | red | strategist |
| 41 | main | Full | Baseline | 1021 | Highlands | 7 | blue | opponent |
| 42 | main | Full | Baseline | 1022 | Highlands | 8 | red | strategist |
| 43 | main | Full | Baseline | 1022 | Highlands | 8 | blue | opponent |
| 44 | main | Full | Baseline | 1023 | Highlands | 9 | red | strategist |
| 45 | main | Full | Baseline | 1023 | Highlands | 9 | blue | strategist |
| 46 | main | Full | Baseline | 1024 | Highlands | 10 | red | opponent |
| 47 | main | Full | Baseline | 1024 | Highlands | 10 | blue | opponent |
| 48 | main | Full | Baseline | 1025 | Highlands | 11 | red | opponent |
| 49 | main | Full | Baseline | 1025 | Highlands | 11 | blue | strategist |
| 50 | main | Full | Baseline | 1026 | Highlands | 12 | red | opponent |
| 51 | main | Full | Baseline | 1026 | Highlands | 12 | blue | strategist |
| 52 | main | Full | Baseline | 1027 | Highlands | 13 | red | strategist |
| 53 | main | Full | Baseline | 1027 | Highlands | 13 | blue | opponent |
| 54 | main | Full | Baseline | 1028 | Highlands | 14 | red | strategist |
| 55 | main | Full | Baseline | 1028 | Highlands | 14 | blue | opponent |
| 56 | main | Full | Baseline | 1029 | Highlands | 15 | red | opponent |
| 57 | main | Full | Baseline | 1029 | Highlands | 15 | blue | strategist |
| 58 | main | Full | Baseline | 1030 | Highlands | 16 | red | opponent |
| 59 | main | Full | Baseline | 1030 | Highlands | 16 | blue | strategist |
| 60 | main | Full | Baseline | 1031 | Contested | 7 | red | opponent |
| 61 | main | Full | Baseline | 1031 | Contested | 7 | blue | opponent |
| 62 | main | Full | Baseline | 1032 | Contested | 8 | red | opponent |
| 63 | main | Full | Baseline | 1032 | Contested | 8 | blue | opponent |
| 64 | main | Full | Baseline | 1033 | Contested | 9 | red | opponent |
| 65 | main | Full | Baseline | 1033 | Contested | 9 | blue | strategist |
| 66 | main | Full | Baseline | 1034 | Contested | 10 | red | opponent |
| 67 | main | Full | Baseline | 1034 | Contested | 10 | blue | opponent |
| 68 | main | Full | Baseline | 1035 | Contested | 11 | red | strategist |
| 69 | main | Full | Baseline | 1035 | Contested | 11 | blue | opponent |
| 70 | main | Full | Baseline | 1036 | Contested | 12 | red | opponent |
| 71 | main | Full | Baseline | 1036 | Contested | 12 | blue | strategist |
| 72 | main | Full | Baseline | 1037 | Contested | 13 | red | opponent |
| 73 | main | Full | Baseline | 1037 | Contested | 13 | blue | strategist |
| 74 | main | Full | Baseline | 1038 | Contested | 14 | red | opponent |
| 75 | main | Full | Baseline | 1038 | Contested | 14 | blue | strategist |
| 76 | main | Full | Baseline | 1039 | Contested | 15 | red | opponent |
| 77 | main | Full | Baseline | 1039 | Contested | 15 | blue | strategist |
| 78 | main | Full | Baseline | 1040 | Contested | 16 | red | opponent |
| 79 | main | Full | Baseline | 1040 | Contested | 16 | blue | strategist |
| 80 | main | Full | Baseline | 1041 | Open | 7 | red | strategist |
| 81 | main | Full | Baseline | 1041 | Open | 7 | blue | strategist |
| 82 | main | Full | Baseline | 1042 | Open | 8 | red | strategist |
| 83 | main | Full | Baseline | 1042 | Open | 8 | blue | strategist |
| 84 | main | Full | Baseline | 1043 | Open | 9 | red | strategist |
| 85 | main | Full | Baseline | 1043 | Open | 9 | blue | opponent |
| 86 | main | Full | Baseline | 1044 | Open | 10 | red | strategist |
| 87 | main | Full | Baseline | 1044 | Open | 10 | blue | strategist |
| 88 | main | Full | Baseline | 1045 | Open | 11 | red | strategist |
| 89 | main | Full | Baseline | 1045 | Open | 11 | blue | strategist |
| 90 | main | Full | Baseline | 1046 | Open | 12 | red | strategist |
| 91 | main | Full | Baseline | 1046 | Open | 12 | blue | strategist |
| 92 | main | Full | Baseline | 1047 | Open | 13 | red | opponent |
| 93 | main | Full | Baseline | 1047 | Open | 13 | blue | strategist |
| 94 | main | Full | Baseline | 1048 | Open | 14 | red | strategist |
| 95 | main | Full | Baseline | 1048 | Open | 14 | blue | opponent |
| 96 | main | Full | Baseline | 1049 | Open | 15 | red | strategist |
| 97 | main | Full | Baseline | 1049 | Open | 15 | blue | opponent |
| 98 | main | Full | Baseline | 1050 | Open | 16 | red | strategist |
| 99 | main | Full | Baseline | 1050 | Open | 16 | blue | opponent |
| 100 | main | Full | Baseline | 1051 | Caves | 7 | red | strategist |
| 101 | main | Full | Baseline | 1051 | Caves | 7 | blue | opponent |
| 102 | main | Full | Baseline | 1052 | Caves | 8 | red | opponent |
| 103 | main | Full | Baseline | 1052 | Caves | 8 | blue | strategist |
| 104 | main | Full | Baseline | 1053 | Caves | 9 | red | opponent |
| 105 | main | Full | Baseline | 1053 | Caves | 9 | blue | strategist |
| 106 | main | Full | Baseline | 1054 | Caves | 10 | red | strategist |
| 107 | main | Full | Baseline | 1054 | Caves | 10 | blue | strategist |
| 108 | main | Full | Baseline | 1055 | Caves | 11 | red | strategist |
| 109 | main | Full | Baseline | 1055 | Caves | 11 | blue | strategist |
| 110 | main | Full | Baseline | 1056 | Caves | 12 | red | opponent |
| 111 | main | Full | Baseline | 1056 | Caves | 12 | blue | strategist |
| 112 | main | Full | Baseline | 1057 | Caves | 13 | red | opponent |
| 113 | main | Full | Baseline | 1057 | Caves | 13 | blue | strategist |
| 114 | main | Full | Baseline | 1058 | Caves | 14 | red | opponent |
| 115 | main | Full | Baseline | 1058 | Caves | 14 | blue | opponent |
| 116 | main | Full | Baseline | 1059 | Caves | 15 | red | strategist |
| 117 | main | Full | Baseline | 1059 | Caves | 15 | blue | strategist |
| 118 | main | Full | Baseline | 1060 | Caves | 16 | red | opponent |
| 119 | main | Full | Baseline | 1060 | Caves | 16 | blue | strategist |
| 120 | main | Full | Baseline | 1061 | Highlands | 7 | red | strategist |
| 121 | main | Full | Baseline | 1061 | Highlands | 7 | blue | strategist |
| 122 | main | Full | Baseline | 1062 | Highlands | 8 | red | strategist |
| 123 | main | Full | Baseline | 1062 | Highlands | 8 | blue | opponent |
| 124 | main | Full | Baseline | 1063 | Highlands | 9 | red | strategist |
| 125 | main | Full | Baseline | 1063 | Highlands | 9 | blue | strategist |
| 126 | main | Full | Baseline | 1064 | Highlands | 10 | red | strategist |
| 127 | main | Full | Baseline | 1064 | Highlands | 10 | blue | strategist |
| 128 | main | Full | Baseline | 1065 | Highlands | 11 | red | opponent |
| 129 | main | Full | Baseline | 1065 | Highlands | 11 | blue | strategist |
| 130 | main | Full | Baseline | 1066 | Highlands | 12 | red | opponent |
| 131 | main | Full | Baseline | 1066 | Highlands | 12 | blue | strategist |
| 132 | main | Full | Baseline | 1067 | Highlands | 13 | red | opponent |
| 133 | main | Full | Baseline | 1067 | Highlands | 13 | blue | strategist |
| 134 | main | Full | Baseline | 1068 | Highlands | 14 | red | strategist |
| 135 | main | Full | Baseline | 1068 | Highlands | 14 | blue | opponent |
| 136 | main | Full | Baseline | 1069 | Highlands | 15 | red | strategist |
| 137 | main | Full | Baseline | 1069 | Highlands | 15 | blue | strategist |
| 138 | main | Full | Baseline | 1070 | Highlands | 16 | red | opponent |
| 139 | main | Full | Baseline | 1070 | Highlands | 16 | blue | strategist |
| 140 | main | Full | Baseline | 1071 | Contested | 7 | red | strategist |
| 141 | main | Full | Baseline | 1071 | Contested | 7 | blue | strategist |
| 142 | main | Full | Baseline | 1072 | Contested | 8 | red | strategist |
| 143 | main | Full | Baseline | 1072 | Contested | 8 | blue | strategist |
| 144 | main | Full | Baseline | 1073 | Contested | 9 | red | opponent |
| 145 | main | Full | Baseline | 1073 | Contested | 9 | blue | opponent |
| 146 | main | Full | Baseline | 1074 | Contested | 10 | red | strategist |
| 147 | main | Full | Baseline | 1074 | Contested | 10 | blue | strategist |
| 148 | main | Full | Baseline | 1075 | Contested | 11 | red | opponent |
| 149 | main | Full | Baseline | 1075 | Contested | 11 | blue | opponent |
| 150 | main | Full | Baseline | 1076 | Contested | 12 | red | opponent |
| 151 | main | Full | Baseline | 1076 | Contested | 12 | blue | strategist |
| 152 | main | Full | Baseline | 1077 | Contested | 13 | red | strategist |
| 153 | main | Full | Baseline | 1077 | Contested | 13 | blue | strategist |
| 154 | main | Full | Baseline | 1078 | Contested | 14 | red | strategist |
| 155 | main | Full | Baseline | 1078 | Contested | 14 | blue | opponent |
| 156 | main | Full | Baseline | 1079 | Contested | 15 | red | opponent |
| 157 | main | Full | Baseline | 1079 | Contested | 15 | blue | strategist |
| 158 | main | Full | Baseline | 1080 | Contested | 16 | red | strategist |
| 159 | main | Full | Baseline | 1080 | Contested | 16 | blue | opponent |
| 160 | main | Full | Rush | 1001 | Open | 15 | red | opponent |
| 161 | main | Full | Rush | 1001 | Open | 15 | blue | strategist |
| 162 | main | Full | Rush | 1002 | Open | 16 | red | strategist |
| 163 | main | Full | Rush | 1002 | Open | 16 | blue | opponent |
| 164 | main | Full | Rush | 1003 | Caves | 7 | red | strategist |
| 165 | main | Full | Rush | 1003 | Caves | 7 | blue | strategist |
| 166 | main | Full | Rush | 1004 | Caves | 8 | red | opponent |
| 167 | main | Full | Rush | 1004 | Caves | 8 | blue | strategist |
| 168 | main | Full | Rush | 1005 | Caves | 9 | red | strategist |
| 169 | main | Full | Rush | 1005 | Caves | 9 | blue | opponent |
| 170 | main | Full | Rush | 1006 | Caves | 10 | red | opponent |
| 171 | main | Full | Rush | 1006 | Caves | 10 | blue | strategist |
| 172 | main | Full | Rush | 1007 | Caves | 11 | red | strategist |
| 173 | main | Full | Rush | 1007 | Caves | 11 | blue | strategist |
| 174 | main | Full | Rush | 1008 | Caves | 12 | red | strategist |
| 175 | main | Full | Rush | 1008 | Caves | 12 | blue | strategist |
| 176 | main | Full | Rush | 1009 | Caves | 13 | red | strategist |
| 177 | main | Full | Rush | 1009 | Caves | 13 | blue | strategist |
| 178 | main | Full | Rush | 1010 | Caves | 14 | red | strategist |
| 179 | main | Full | Rush | 1010 | Caves | 14 | blue | opponent |
| 180 | main | Full | Rush | 1011 | Caves | 15 | red | strategist |
| 181 | main | Full | Rush | 1011 | Caves | 15 | blue | strategist |
| 182 | main | Full | Rush | 1012 | Caves | 16 | red | strategist |
| 183 | main | Full | Rush | 1012 | Caves | 16 | blue | strategist |
| 184 | main | Full | Rush | 1013 | Highlands | 7 | red | strategist |
| 185 | main | Full | Rush | 1013 | Highlands | 7 | blue | strategist |
| 186 | main | Full | Rush | 1014 | Highlands | 8 | red | strategist |
| 187 | main | Full | Rush | 1014 | Highlands | 8 | blue | strategist |
| 188 | main | Full | Rush | 1015 | Highlands | 9 | red | strategist |
| 189 | main | Full | Rush | 1015 | Highlands | 9 | blue | strategist |
| 190 | main | Full | Rush | 1016 | Highlands | 10 | red | strategist |
| 191 | main | Full | Rush | 1016 | Highlands | 10 | blue | strategist |
| 192 | main | Full | Rush | 1017 | Highlands | 11 | red | opponent |
| 193 | main | Full | Rush | 1017 | Highlands | 11 | blue | strategist |
| 194 | main | Full | Rush | 1018 | Highlands | 12 | red | strategist |
| 195 | main | Full | Rush | 1018 | Highlands | 12 | blue | strategist |
| 196 | main | Full | Rush | 1019 | Highlands | 13 | red | strategist |
| 197 | main | Full | Rush | 1019 | Highlands | 13 | blue | strategist |
| 198 | main | Full | Rush | 1020 | Highlands | 14 | red | opponent |
| 199 | main | Full | Rush | 1020 | Highlands | 14 | blue | strategist |
| 200 | main | Full | Rush | 1021 | Highlands | 15 | red | opponent |
| 201 | main | Full | Rush | 1021 | Highlands | 15 | blue | strategist |
| 202 | main | Full | Rush | 1022 | Highlands | 16 | red | strategist |
| 203 | main | Full | Rush | 1022 | Highlands | 16 | blue | strategist |
| 204 | main | Full | Rush | 1023 | Contested | 7 | red | strategist |
| 205 | main | Full | Rush | 1023 | Contested | 7 | blue | strategist |
| 206 | main | Full | Rush | 1024 | Contested | 8 | red | strategist |
| 207 | main | Full | Rush | 1024 | Contested | 8 | blue | strategist |
| 208 | main | Full | Rush | 1025 | Contested | 9 | red | strategist |
| 209 | main | Full | Rush | 1025 | Contested | 9 | blue | strategist |
| 210 | main | Full | Rush | 1026 | Contested | 10 | red | opponent |
| 211 | main | Full | Rush | 1026 | Contested | 10 | blue | opponent |
| 212 | main | Full | Rush | 1027 | Contested | 11 | red | strategist |
| 213 | main | Full | Rush | 1027 | Contested | 11 | blue | strategist |
| 214 | main | Full | Rush | 1028 | Contested | 12 | red | strategist |
| 215 | main | Full | Rush | 1028 | Contested | 12 | blue | strategist |
| 216 | main | Full | Rush | 1029 | Contested | 13 | red | strategist |
| 217 | main | Full | Rush | 1029 | Contested | 13 | blue | opponent |
| 218 | main | Full | Rush | 1030 | Contested | 14 | red | strategist |
| 219 | main | Full | Rush | 1030 | Contested | 14 | blue | strategist |
| 220 | main | Full | Rush | 1031 | Contested | 15 | red | strategist |
| 221 | main | Full | Rush | 1031 | Contested | 15 | blue | strategist |
| 222 | main | Full | Rush | 1032 | Contested | 16 | red | strategist |
| 223 | main | Full | Rush | 1032 | Contested | 16 | blue | strategist |
| 224 | main | Full | Rush | 1033 | Open | 7 | red | strategist |
| 225 | main | Full | Rush | 1033 | Open | 7 | blue | strategist |
| 226 | main | Full | Rush | 1034 | Open | 8 | red | strategist |
| 227 | main | Full | Rush | 1034 | Open | 8 | blue | strategist |
| 228 | main | Full | Rush | 1035 | Open | 9 | red | strategist |
| 229 | main | Full | Rush | 1035 | Open | 9 | blue | strategist |
| 230 | main | Full | Rush | 1036 | Open | 10 | red | strategist |
| 231 | main | Full | Rush | 1036 | Open | 10 | blue | strategist |
| 232 | main | Full | Rush | 1037 | Open | 11 | red | strategist |
| 233 | main | Full | Rush | 1037 | Open | 11 | blue | strategist |
| 234 | main | Full | Rush | 1038 | Open | 12 | red | strategist |
| 235 | main | Full | Rush | 1038 | Open | 12 | blue | strategist |
| 236 | main | Full | Rush | 1039 | Open | 13 | red | strategist |
| 237 | main | Full | Rush | 1039 | Open | 13 | blue | strategist |
| 238 | main | Full | Rush | 1040 | Open | 14 | red | strategist |
| 239 | main | Full | Rush | 1040 | Open | 14 | blue | opponent |
| 240 | main | Full | Rush | 1041 | Open | 15 | red | strategist |
| 241 | main | Full | Rush | 1041 | Open | 15 | blue | strategist |
| 242 | main | Full | Rush | 1042 | Open | 16 | red | strategist |
| 243 | main | Full | Rush | 1042 | Open | 16 | blue | strategist |
| 244 | main | Full | Rush | 1043 | Caves | 7 | red | strategist |
| 245 | main | Full | Rush | 1043 | Caves | 7 | blue | strategist |
| 246 | main | Full | Rush | 1044 | Caves | 8 | red | strategist |
| 247 | main | Full | Rush | 1044 | Caves | 8 | blue | strategist |
| 248 | main | Full | Rush | 1045 | Caves | 9 | red | strategist |
| 249 | main | Full | Rush | 1045 | Caves | 9 | blue | strategist |
| 250 | main | Full | Rush | 1046 | Caves | 10 | red | strategist |
| 251 | main | Full | Rush | 1046 | Caves | 10 | blue | strategist |
| 252 | main | Full | Rush | 1047 | Caves | 11 | red | strategist |
| 253 | main | Full | Rush | 1047 | Caves | 11 | blue | strategist |
| 254 | main | Full | Rush | 1048 | Caves | 12 | red | strategist |
| 255 | main | Full | Rush | 1048 | Caves | 12 | blue | strategist |
| 256 | main | Full | Rush | 1049 | Caves | 13 | red | strategist |
| 257 | main | Full | Rush | 1049 | Caves | 13 | blue | strategist |
| 258 | main | Full | Rush | 1050 | Caves | 14 | red | strategist |
| 259 | main | Full | Rush | 1050 | Caves | 14 | blue | strategist |
| 260 | main | Full | Rush | 1051 | Caves | 15 | red | strategist |
| 261 | main | Full | Rush | 1051 | Caves | 15 | blue | strategist |
| 262 | main | Full | Rush | 1052 | Caves | 16 | red | strategist |
| 263 | main | Full | Rush | 1052 | Caves | 16 | blue | strategist |
| 264 | main | Full | Rush | 1053 | Highlands | 7 | red | strategist |
| 265 | main | Full | Rush | 1053 | Highlands | 7 | blue | strategist |
| 266 | main | Full | Rush | 1054 | Highlands | 8 | red | strategist |
| 267 | main | Full | Rush | 1054 | Highlands | 8 | blue | strategist |
| 268 | main | Full | Rush | 1055 | Highlands | 9 | red | strategist |
| 269 | main | Full | Rush | 1055 | Highlands | 9 | blue | strategist |
| 270 | main | Full | Rush | 1056 | Highlands | 10 | red | strategist |
| 271 | main | Full | Rush | 1056 | Highlands | 10 | blue | strategist |
| 272 | main | Full | Rush | 1057 | Highlands | 11 | red | strategist |
| 273 | main | Full | Rush | 1057 | Highlands | 11 | blue | strategist |
| 274 | main | Full | Rush | 1058 | Highlands | 12 | red | strategist |
| 275 | main | Full | Rush | 1058 | Highlands | 12 | blue | strategist |
| 276 | main | Full | Rush | 1059 | Highlands | 13 | red | strategist |
| 277 | main | Full | Rush | 1059 | Highlands | 13 | blue | strategist |
| 278 | main | Full | Rush | 1060 | Highlands | 14 | red | strategist |
| 279 | main | Full | Rush | 1060 | Highlands | 14 | blue | strategist |
| 280 | main | Full | Rush | 1061 | Highlands | 15 | red | strategist |
| 281 | main | Full | Rush | 1061 | Highlands | 15 | blue | strategist |
| 282 | main | Full | Rush | 1062 | Highlands | 16 | red | strategist |
| 283 | main | Full | Rush | 1062 | Highlands | 16 | blue | strategist |
| 284 | main | Full | Rush | 1063 | Contested | 7 | red | strategist |
| 285 | main | Full | Rush | 1063 | Contested | 7 | blue | strategist |
| 286 | main | Full | Rush | 1064 | Contested | 8 | red | strategist |
| 287 | main | Full | Rush | 1064 | Contested | 8 | blue | strategist |
| 288 | main | Full | Rush | 1065 | Contested | 9 | red | strategist |
| 289 | main | Full | Rush | 1065 | Contested | 9 | blue | strategist |
| 290 | main | Full | Rush | 1066 | Contested | 10 | red | strategist |
| 291 | main | Full | Rush | 1066 | Contested | 10 | blue | strategist |
| 292 | main | Full | Rush | 1067 | Contested | 11 | red | strategist |
| 293 | main | Full | Rush | 1067 | Contested | 11 | blue | strategist |
| 294 | main | Full | Rush | 1068 | Contested | 12 | red | strategist |
| 295 | main | Full | Rush | 1068 | Contested | 12 | blue | opponent |
| 296 | main | Full | Rush | 1069 | Contested | 13 | red | opponent |
| 297 | main | Full | Rush | 1069 | Contested | 13 | blue | strategist |
| 298 | main | Full | Rush | 1070 | Contested | 14 | red | strategist |
| 299 | main | Full | Rush | 1070 | Contested | 14 | blue | strategist |
| 300 | main | Full | Rush | 1071 | Contested | 15 | red | opponent |
| 301 | main | Full | Rush | 1071 | Contested | 15 | blue | strategist |
| 302 | main | Full | Rush | 1072 | Contested | 16 | red | strategist |
| 303 | main | Full | Rush | 1072 | Contested | 16 | blue | strategist |
| 304 | main | Full | Rush | 1073 | Open | 7 | red | strategist |
| 305 | main | Full | Rush | 1073 | Open | 7 | blue | strategist |
| 306 | main | Full | Rush | 1074 | Open | 8 | red | strategist |
| 307 | main | Full | Rush | 1074 | Open | 8 | blue | opponent |
| 308 | main | Full | Rush | 1075 | Open | 9 | red | strategist |
| 309 | main | Full | Rush | 1075 | Open | 9 | blue | strategist |
| 310 | main | Full | Rush | 1076 | Open | 10 | red | strategist |
| 311 | main | Full | Rush | 1076 | Open | 10 | blue | strategist |
| 312 | main | Full | Rush | 1077 | Open | 11 | red | opponent |
| 313 | main | Full | Rush | 1077 | Open | 11 | blue | strategist |
| 314 | main | Full | Rush | 1078 | Open | 12 | red | strategist |
| 315 | main | Full | Rush | 1078 | Open | 12 | blue | opponent |
| 316 | main | Full | Rush | 1079 | Open | 13 | red | strategist |
| 317 | main | Full | Rush | 1079 | Open | 13 | blue | strategist |
| 318 | main | Full | Rush | 1080 | Open | 14 | red | strategist |
| 319 | main | Full | Rush | 1080 | Open | 14 | blue | strategist |
| 320 | main | Full | Economy | 1001 | Caves | 13 | red | opponent |
| 321 | main | Full | Economy | 1001 | Caves | 13 | blue | strategist |
| 322 | main | Full | Economy | 1002 | Caves | 14 | red | strategist |
| 323 | main | Full | Economy | 1002 | Caves | 14 | blue | opponent |
| 324 | main | Full | Economy | 1003 | Caves | 15 | red | strategist |
| 325 | main | Full | Economy | 1003 | Caves | 15 | blue | opponent |
| 326 | main | Full | Economy | 1004 | Caves | 16 | red | opponent |
| 327 | main | Full | Economy | 1004 | Caves | 16 | blue | opponent |
| 328 | main | Full | Economy | 1005 | Highlands | 7 | red | strategist |
| 329 | main | Full | Economy | 1005 | Highlands | 7 | blue | opponent |
| 330 | main | Full | Economy | 1006 | Highlands | 8 | red | opponent |
| 331 | main | Full | Economy | 1006 | Highlands | 8 | blue | opponent |
| 332 | main | Full | Economy | 1007 | Highlands | 9 | red | opponent |
| 333 | main | Full | Economy | 1007 | Highlands | 9 | blue | opponent |
| 334 | main | Full | Economy | 1008 | Highlands | 10 | red | opponent |
| 335 | main | Full | Economy | 1008 | Highlands | 10 | blue | strategist |
| 336 | main | Full | Economy | 1009 | Highlands | 11 | red | opponent |
| 337 | main | Full | Economy | 1009 | Highlands | 11 | blue | strategist |
| 338 | main | Full | Economy | 1010 | Highlands | 12 | red | opponent |
| 339 | main | Full | Economy | 1010 | Highlands | 12 | blue | strategist |
| 340 | main | Full | Economy | 1011 | Highlands | 13 | red | opponent |
| 341 | main | Full | Economy | 1011 | Highlands | 13 | blue | strategist |
| 342 | main | Full | Economy | 1012 | Highlands | 14 | red | opponent |
| 343 | main | Full | Economy | 1012 | Highlands | 14 | blue | opponent |
| 344 | main | Full | Economy | 1013 | Highlands | 15 | red | opponent |
| 345 | main | Full | Economy | 1013 | Highlands | 15 | blue | strategist |
| 346 | main | Full | Economy | 1014 | Highlands | 16 | red | strategist |
| 347 | main | Full | Economy | 1014 | Highlands | 16 | blue | strategist |
| 348 | main | Full | Economy | 1015 | Contested | 7 | red | strategist |
| 349 | main | Full | Economy | 1015 | Contested | 7 | blue | opponent |
| 350 | main | Full | Economy | 1016 | Contested | 8 | red | strategist |
| 351 | main | Full | Economy | 1016 | Contested | 8 | blue | opponent |
| 352 | main | Full | Economy | 1017 | Contested | 9 | red | strategist |
| 353 | main | Full | Economy | 1017 | Contested | 9 | blue | opponent |
| 354 | main | Full | Economy | 1018 | Contested | 10 | red | strategist |
| 355 | main | Full | Economy | 1018 | Contested | 10 | blue | opponent |
| 356 | main | Full | Economy | 1019 | Contested | 11 | red | strategist |
| 357 | main | Full | Economy | 1019 | Contested | 11 | blue | strategist |
| 358 | main | Full | Economy | 1020 | Contested | 12 | red | strategist |
| 359 | main | Full | Economy | 1020 | Contested | 12 | blue | strategist |
| 360 | main | Full | Economy | 1021 | Contested | 13 | red | strategist |
| 361 | main | Full | Economy | 1021 | Contested | 13 | blue | strategist |
| 362 | main | Full | Economy | 1022 | Contested | 14 | red | strategist |
| 363 | main | Full | Economy | 1022 | Contested | 14 | blue | strategist |
| 364 | main | Full | Economy | 1023 | Contested | 15 | red | opponent |
| 365 | main | Full | Economy | 1023 | Contested | 15 | blue | strategist |
| 366 | main | Full | Economy | 1024 | Contested | 16 | red | opponent |
| 367 | main | Full | Economy | 1024 | Contested | 16 | blue | opponent |
| 368 | main | Full | Economy | 1025 | Open | 7 | red | opponent |
| 369 | main | Full | Economy | 1025 | Open | 7 | blue | strategist |
| 370 | main | Full | Economy | 1026 | Open | 8 | red | strategist |
| 371 | main | Full | Economy | 1026 | Open | 8 | blue | opponent |
| 372 | main | Full | Economy | 1027 | Open | 9 | red | strategist |
| 373 | main | Full | Economy | 1027 | Open | 9 | blue | opponent |
| 374 | main | Full | Economy | 1028 | Open | 10 | red | opponent |
| 375 | main | Full | Economy | 1028 | Open | 10 | blue | opponent |
| 376 | main | Full | Economy | 1029 | Open | 11 | red | opponent |
| 377 | main | Full | Economy | 1029 | Open | 11 | blue | opponent |
| 378 | main | Full | Economy | 1030 | Open | 12 | red | opponent |
| 379 | main | Full | Economy | 1030 | Open | 12 | blue | opponent |
| 380 | main | Full | Economy | 1031 | Open | 13 | red | opponent |
| 381 | main | Full | Economy | 1031 | Open | 13 | blue | opponent |
| 382 | main | Full | Economy | 1032 | Open | 14 | red | opponent |
| 383 | main | Full | Economy | 1032 | Open | 14 | blue | opponent |
| 384 | main | Full | Economy | 1033 | Open | 15 | red | strategist |
| 385 | main | Full | Economy | 1033 | Open | 15 | blue | opponent |
| 386 | main | Full | Economy | 1034 | Open | 16 | red | opponent |
| 387 | main | Full | Economy | 1034 | Open | 16 | blue | strategist |
| 388 | main | Full | Economy | 1035 | Caves | 7 | red | strategist |
| 389 | main | Full | Economy | 1035 | Caves | 7 | blue | opponent |
| 390 | main | Full | Economy | 1036 | Caves | 8 | red | opponent |
| 391 | main | Full | Economy | 1036 | Caves | 8 | blue | strategist |
| 392 | main | Full | Economy | 1037 | Caves | 9 | red | opponent |
| 393 | main | Full | Economy | 1037 | Caves | 9 | blue | opponent |
| 394 | main | Full | Economy | 1038 | Caves | 10 | red | opponent |
| 395 | main | Full | Economy | 1038 | Caves | 10 | blue | opponent |
| 396 | main | Full | Economy | 1039 | Caves | 11 | red | opponent |
| 397 | main | Full | Economy | 1039 | Caves | 11 | blue | opponent |
| 398 | main | Full | Economy | 1040 | Caves | 12 | red | strategist |
| 399 | main | Full | Economy | 1040 | Caves | 12 | blue | opponent |
| 400 | main | Full | Economy | 1041 | Caves | 13 | red | opponent |
| 401 | main | Full | Economy | 1041 | Caves | 13 | blue | strategist |
| 402 | main | Full | Economy | 1042 | Caves | 14 | red | strategist |
| 403 | main | Full | Economy | 1042 | Caves | 14 | blue | opponent |
| 404 | main | Full | Economy | 1043 | Caves | 15 | red | opponent |
| 405 | main | Full | Economy | 1043 | Caves | 15 | blue | opponent |
| 406 | main | Full | Economy | 1044 | Caves | 16 | red | opponent |
| 407 | main | Full | Economy | 1044 | Caves | 16 | blue | opponent |
| 408 | main | Full | Economy | 1045 | Highlands | 7 | red | strategist |
| 409 | main | Full | Economy | 1045 | Highlands | 7 | blue | opponent |
| 410 | main | Full | Economy | 1046 | Highlands | 8 | red | opponent |
| 411 | main | Full | Economy | 1046 | Highlands | 8 | blue | strategist |
| 412 | main | Full | Economy | 1047 | Highlands | 9 | red | strategist |
| 413 | main | Full | Economy | 1047 | Highlands | 9 | blue | opponent |
| 414 | main | Full | Economy | 1048 | Highlands | 10 | red | strategist |
| 415 | main | Full | Economy | 1048 | Highlands | 10 | blue | opponent |
| 416 | main | Full | Economy | 1049 | Highlands | 11 | red | opponent |
| 417 | main | Full | Economy | 1049 | Highlands | 11 | blue | strategist |
| 418 | main | Full | Economy | 1050 | Highlands | 12 | red | strategist |
| 419 | main | Full | Economy | 1050 | Highlands | 12 | blue | opponent |
| 420 | main | Full | Economy | 1051 | Highlands | 13 | red | opponent |
| 421 | main | Full | Economy | 1051 | Highlands | 13 | blue | opponent |
| 422 | main | Full | Economy | 1052 | Highlands | 14 | red | opponent |
| 423 | main | Full | Economy | 1052 | Highlands | 14 | blue | opponent |
| 424 | main | Full | Economy | 1053 | Highlands | 15 | red | opponent |
| 425 | main | Full | Economy | 1053 | Highlands | 15 | blue | strategist |
| 426 | main | Full | Economy | 1054 | Highlands | 16 | red | strategist |
| 427 | main | Full | Economy | 1054 | Highlands | 16 | blue | strategist |
| 428 | main | Full | Economy | 1055 | Contested | 7 | red | strategist |
| 429 | main | Full | Economy | 1055 | Contested | 7 | blue | opponent |
| 430 | main | Full | Economy | 1056 | Contested | 8 | red | strategist |
| 431 | main | Full | Economy | 1056 | Contested | 8 | blue | strategist |
| 432 | main | Full | Economy | 1057 | Contested | 9 | red | strategist |
| 433 | main | Full | Economy | 1057 | Contested | 9 | blue | opponent |
| 434 | main | Full | Economy | 1058 | Contested | 10 | red | opponent |
| 435 | main | Full | Economy | 1058 | Contested | 10 | blue | strategist |
| 436 | main | Full | Economy | 1059 | Contested | 11 | red | strategist |
| 437 | main | Full | Economy | 1059 | Contested | 11 | blue | strategist |
| 438 | main | Full | Economy | 1060 | Contested | 12 | red | opponent |
| 439 | main | Full | Economy | 1060 | Contested | 12 | blue | opponent |
| 440 | main | Full | Economy | 1061 | Contested | 13 | red | strategist |
| 441 | main | Full | Economy | 1061 | Contested | 13 | blue | strategist |
| 442 | main | Full | Economy | 1062 | Contested | 14 | red | opponent |
| 443 | main | Full | Economy | 1062 | Contested | 14 | blue | opponent |
| 444 | main | Full | Economy | 1063 | Contested | 15 | red | strategist |
| 445 | main | Full | Economy | 1063 | Contested | 15 | blue | strategist |
| 446 | main | Full | Economy | 1064 | Contested | 16 | red | strategist |
| 447 | main | Full | Economy | 1064 | Contested | 16 | blue | strategist |
| 448 | main | Full | Economy | 1065 | Open | 7 | red | opponent |
| 449 | main | Full | Economy | 1065 | Open | 7 | blue | opponent |
| 450 | main | Full | Economy | 1066 | Open | 8 | red | strategist |
| 451 | main | Full | Economy | 1066 | Open | 8 | blue | opponent |
| 452 | main | Full | Economy | 1067 | Open | 9 | red | opponent |
| 453 | main | Full | Economy | 1067 | Open | 9 | blue | strategist |
| 454 | main | Full | Economy | 1068 | Open | 10 | red | strategist |
| 455 | main | Full | Economy | 1068 | Open | 10 | blue | opponent |
| 456 | main | Full | Economy | 1069 | Open | 11 | red | strategist |
| 457 | main | Full | Economy | 1069 | Open | 11 | blue | opponent |
| 458 | main | Full | Economy | 1070 | Open | 12 | red | opponent |
| 459 | main | Full | Economy | 1070 | Open | 12 | blue | strategist |
| 460 | main | Full | Economy | 1071 | Open | 13 | red | strategist |
| 461 | main | Full | Economy | 1071 | Open | 13 | blue | opponent |
| 462 | main | Full | Economy | 1072 | Open | 14 | red | opponent |
| 463 | main | Full | Economy | 1072 | Open | 14 | blue | opponent |
| 464 | main | Full | Economy | 1073 | Open | 15 | red | strategist |
| 465 | main | Full | Economy | 1073 | Open | 15 | blue | opponent |
| 466 | main | Full | Economy | 1074 | Open | 16 | red | opponent |
| 467 | main | Full | Economy | 1074 | Open | 16 | blue | opponent |
| 468 | main | Full | Economy | 1075 | Caves | 7 | red | strategist |
| 469 | main | Full | Economy | 1075 | Caves | 7 | blue | opponent |
| 470 | main | Full | Economy | 1076 | Caves | 8 | red | opponent |
| 471 | main | Full | Economy | 1076 | Caves | 8 | blue | strategist |
| 472 | main | Full | Economy | 1077 | Caves | 9 | red | opponent |
| 473 | main | Full | Economy | 1077 | Caves | 9 | blue | opponent |
| 474 | main | Full | Economy | 1078 | Caves | 10 | red | opponent |
| 475 | main | Full | Economy | 1078 | Caves | 10 | blue | opponent |
| 476 | main | Full | Economy | 1079 | Caves | 11 | red | opponent |
| 477 | main | Full | Economy | 1079 | Caves | 11 | blue | strategist |
| 478 | main | Full | Economy | 1080 | Caves | 12 | red | opponent |
| 479 | main | Full | Economy | 1080 | Caves | 12 | blue | opponent |
| 480 | main | Full | Turtle | 1001 | Highlands | 11 | red | opponent |
| 481 | main | Full | Turtle | 1001 | Highlands | 11 | blue | strategist |
| 482 | main | Full | Turtle | 1002 | Highlands | 12 | red | strategist |
| 483 | main | Full | Turtle | 1002 | Highlands | 12 | blue | opponent |
| 484 | main | Full | Turtle | 1003 | Highlands | 13 | red | strategist |
| 485 | main | Full | Turtle | 1003 | Highlands | 13 | blue | strategist |
| 486 | main | Full | Turtle | 1004 | Highlands | 14 | red | strategist |
| 487 | main | Full | Turtle | 1004 | Highlands | 14 | blue | strategist |
| 488 | main | Full | Turtle | 1005 | Highlands | 15 | red | strategist |
| 489 | main | Full | Turtle | 1005 | Highlands | 15 | blue | opponent |
| 490 | main | Full | Turtle | 1006 | Highlands | 16 | red | strategist |
| 491 | main | Full | Turtle | 1006 | Highlands | 16 | blue | strategist |
| 492 | main | Full | Turtle | 1007 | Contested | 7 | red | strategist |
| 493 | main | Full | Turtle | 1007 | Contested | 7 | blue | opponent |
| 494 | main | Full | Turtle | 1008 | Contested | 8 | red | strategist |
| 495 | main | Full | Turtle | 1008 | Contested | 8 | blue | opponent |
| 496 | main | Full | Turtle | 1009 | Contested | 9 | red | opponent |
| 497 | main | Full | Turtle | 1009 | Contested | 9 | blue | opponent |
| 498 | main | Full | Turtle | 1010 | Contested | 10 | red | opponent |
| 499 | main | Full | Turtle | 1010 | Contested | 10 | blue | strategist |
| 500 | main | Full | Turtle | 1011 | Contested | 11 | red | opponent |
| 501 | main | Full | Turtle | 1011 | Contested | 11 | blue | strategist |
| 502 | main | Full | Turtle | 1012 | Contested | 12 | red | strategist |
| 503 | main | Full | Turtle | 1012 | Contested | 12 | blue | opponent |
| 504 | main | Full | Turtle | 1013 | Contested | 13 | red | strategist |
| 505 | main | Full | Turtle | 1013 | Contested | 13 | blue | strategist |
| 506 | main | Full | Turtle | 1014 | Contested | 14 | red | strategist |
| 507 | main | Full | Turtle | 1014 | Contested | 14 | blue | strategist |
| 508 | main | Full | Turtle | 1015 | Contested | 15 | red | strategist |
| 509 | main | Full | Turtle | 1015 | Contested | 15 | blue | strategist |
| 510 | main | Full | Turtle | 1016 | Contested | 16 | red | strategist |
| 511 | main | Full | Turtle | 1016 | Contested | 16 | blue | opponent |
| 512 | main | Full | Turtle | 1017 | Open | 7 | red | strategist |
| 513 | main | Full | Turtle | 1017 | Open | 7 | blue | strategist |
| 514 | main | Full | Turtle | 1018 | Open | 8 | red | opponent |
| 515 | main | Full | Turtle | 1018 | Open | 8 | blue | opponent |
| 516 | main | Full | Turtle | 1019 | Open | 9 | red | opponent |
| 517 | main | Full | Turtle | 1019 | Open | 9 | blue | opponent |
| 518 | main | Full | Turtle | 1020 | Open | 10 | red | opponent |
| 519 | main | Full | Turtle | 1020 | Open | 10 | blue | strategist |
| 520 | main | Full | Turtle | 1021 | Open | 11 | red | strategist |
| 521 | main | Full | Turtle | 1021 | Open | 11 | blue | opponent |
| 522 | main | Full | Turtle | 1022 | Open | 12 | red | opponent |
| 523 | main | Full | Turtle | 1022 | Open | 12 | blue | strategist |
| 524 | main | Full | Turtle | 1023 | Open | 13 | red | strategist |
| 525 | main | Full | Turtle | 1023 | Open | 13 | blue | strategist |
| 526 | main | Full | Turtle | 1024 | Open | 14 | red | strategist |
| 527 | main | Full | Turtle | 1024 | Open | 14 | blue | opponent |
| 528 | main | Full | Turtle | 1025 | Open | 15 | red | opponent |
| 529 | main | Full | Turtle | 1025 | Open | 15 | blue | strategist |
| 530 | main | Full | Turtle | 1026 | Open | 16 | red | opponent |
| 531 | main | Full | Turtle | 1026 | Open | 16 | blue | strategist |
| 532 | main | Full | Turtle | 1027 | Caves | 7 | red | strategist |
| 533 | main | Full | Turtle | 1027 | Caves | 7 | blue | strategist |
| 534 | main | Full | Turtle | 1028 | Caves | 8 | red | strategist |
| 535 | main | Full | Turtle | 1028 | Caves | 8 | blue | strategist |
| 536 | main | Full | Turtle | 1029 | Caves | 9 | red | strategist |
| 537 | main | Full | Turtle | 1029 | Caves | 9 | blue | opponent |
| 538 | main | Full | Turtle | 1030 | Caves | 10 | red | strategist |
| 539 | main | Full | Turtle | 1030 | Caves | 10 | blue | opponent |
| 540 | main | Full | Turtle | 1031 | Caves | 11 | red | strategist |
| 541 | main | Full | Turtle | 1031 | Caves | 11 | blue | opponent |
| 542 | main | Full | Turtle | 1032 | Caves | 12 | red | opponent |
| 543 | main | Full | Turtle | 1032 | Caves | 12 | blue | strategist |
| 544 | main | Full | Turtle | 1033 | Caves | 13 | red | opponent |
| 545 | main | Full | Turtle | 1033 | Caves | 13 | blue | opponent |
| 546 | main | Full | Turtle | 1034 | Caves | 14 | red | opponent |
| 547 | main | Full | Turtle | 1034 | Caves | 14 | blue | opponent |
| 548 | main | Full | Turtle | 1035 | Caves | 15 | red | strategist |
| 549 | main | Full | Turtle | 1035 | Caves | 15 | blue | strategist |
| 550 | main | Full | Turtle | 1036 | Caves | 16 | red | opponent |
| 551 | main | Full | Turtle | 1036 | Caves | 16 | blue | strategist |
| 552 | main | Full | Turtle | 1037 | Highlands | 7 | red | strategist |
| 553 | main | Full | Turtle | 1037 | Highlands | 7 | blue | opponent |
| 554 | main | Full | Turtle | 1038 | Highlands | 8 | red | strategist |
| 555 | main | Full | Turtle | 1038 | Highlands | 8 | blue | opponent |
| 556 | main | Full | Turtle | 1039 | Highlands | 9 | red | strategist |
| 557 | main | Full | Turtle | 1039 | Highlands | 9 | blue | strategist |
| 558 | main | Full | Turtle | 1040 | Highlands | 10 | red | opponent |
| 559 | main | Full | Turtle | 1040 | Highlands | 10 | blue | strategist |
| 560 | main | Full | Turtle | 1041 | Highlands | 11 | red | opponent |
| 561 | main | Full | Turtle | 1041 | Highlands | 11 | blue | strategist |
| 562 | main | Full | Turtle | 1042 | Highlands | 12 | red | strategist |
| 563 | main | Full | Turtle | 1042 | Highlands | 12 | blue | strategist |
| 564 | main | Full | Turtle | 1043 | Highlands | 13 | red | opponent |
| 565 | main | Full | Turtle | 1043 | Highlands | 13 | blue | opponent |
| 566 | main | Full | Turtle | 1044 | Highlands | 14 | red | opponent |
| 567 | main | Full | Turtle | 1044 | Highlands | 14 | blue | strategist |
| 568 | main | Full | Turtle | 1045 | Highlands | 15 | red | strategist |
| 569 | main | Full | Turtle | 1045 | Highlands | 15 | blue | strategist |
| 570 | main | Full | Turtle | 1046 | Highlands | 16 | red | opponent |
| 571 | main | Full | Turtle | 1046 | Highlands | 16 | blue | strategist |
| 572 | main | Full | Turtle | 1047 | Contested | 7 | red | opponent |
| 573 | main | Full | Turtle | 1047 | Contested | 7 | blue | opponent |
| 574 | main | Full | Turtle | 1048 | Contested | 8 | red | strategist |
| 575 | main | Full | Turtle | 1048 | Contested | 8 | blue | opponent |
| 576 | main | Full | Turtle | 1049 | Contested | 9 | red | strategist |
| 577 | main | Full | Turtle | 1049 | Contested | 9 | blue | strategist |
| 578 | main | Full | Turtle | 1050 | Contested | 10 | red | strategist |
| 579 | main | Full | Turtle | 1050 | Contested | 10 | blue | strategist |
| 580 | main | Full | Turtle | 1051 | Contested | 11 | red | opponent |
| 581 | main | Full | Turtle | 1051 | Contested | 11 | blue | strategist |
| 582 | main | Full | Turtle | 1052 | Contested | 12 | red | strategist |
| 583 | main | Full | Turtle | 1052 | Contested | 12 | blue | strategist |
| 584 | main | Full | Turtle | 1053 | Contested | 13 | red | opponent |
| 585 | main | Full | Turtle | 1053 | Contested | 13 | blue | strategist |
| 586 | main | Full | Turtle | 1054 | Contested | 14 | red | strategist |
| 587 | main | Full | Turtle | 1054 | Contested | 14 | blue | strategist |
| 588 | main | Full | Turtle | 1055 | Contested | 15 | red | opponent |
| 589 | main | Full | Turtle | 1055 | Contested | 15 | blue | strategist |
| 590 | main | Full | Turtle | 1056 | Contested | 16 | red | strategist |
| 591 | main | Full | Turtle | 1056 | Contested | 16 | blue | opponent |
| 592 | main | Full | Turtle | 1057 | Open | 7 | red | opponent |
| 593 | main | Full | Turtle | 1057 | Open | 7 | blue | strategist |
| 594 | main | Full | Turtle | 1058 | Open | 8 | red | strategist |
| 595 | main | Full | Turtle | 1058 | Open | 8 | blue | opponent |
| 596 | main | Full | Turtle | 1059 | Open | 9 | red | strategist |
| 597 | main | Full | Turtle | 1059 | Open | 9 | blue | opponent |
| 598 | main | Full | Turtle | 1060 | Open | 10 | red | strategist |
| 599 | main | Full | Turtle | 1060 | Open | 10 | blue | opponent |
| 600 | main | Full | Turtle | 1061 | Open | 11 | red | opponent |
| 601 | main | Full | Turtle | 1061 | Open | 11 | blue | opponent |
| 602 | main | Full | Turtle | 1062 | Open | 12 | red | strategist |
| 603 | main | Full | Turtle | 1062 | Open | 12 | blue | strategist |
| 604 | main | Full | Turtle | 1063 | Open | 13 | red | strategist |
| 605 | main | Full | Turtle | 1063 | Open | 13 | blue | opponent |
| 606 | main | Full | Turtle | 1064 | Open | 14 | red | strategist |
| 607 | main | Full | Turtle | 1064 | Open | 14 | blue | opponent |
| 608 | main | Full | Turtle | 1065 | Open | 15 | red | opponent |
| 609 | main | Full | Turtle | 1065 | Open | 15 | blue | opponent |
| 610 | main | Full | Turtle | 1066 | Open | 16 | red | strategist |
| 611 | main | Full | Turtle | 1066 | Open | 16 | blue | opponent |
| 612 | main | Full | Turtle | 1067 | Caves | 7 | red | strategist |
| 613 | main | Full | Turtle | 1067 | Caves | 7 | blue | opponent |
| 614 | main | Full | Turtle | 1068 | Caves | 8 | red | strategist |
| 615 | main | Full | Turtle | 1068 | Caves | 8 | blue | strategist |
| 616 | main | Full | Turtle | 1069 | Caves | 9 | red | opponent |
| 617 | main | Full | Turtle | 1069 | Caves | 9 | blue | opponent |
| 618 | main | Full | Turtle | 1070 | Caves | 10 | red | opponent |
| 619 | main | Full | Turtle | 1070 | Caves | 10 | blue | opponent |
| 620 | main | Full | Turtle | 1071 | Caves | 11 | red | opponent |
| 621 | main | Full | Turtle | 1071 | Caves | 11 | blue | strategist |
| 622 | main | Full | Turtle | 1072 | Caves | 12 | red | opponent |
| 623 | main | Full | Turtle | 1072 | Caves | 12 | blue | strategist |
| 624 | main | Full | Turtle | 1073 | Caves | 13 | red | strategist |
| 625 | main | Full | Turtle | 1073 | Caves | 13 | blue | strategist |
| 626 | main | Full | Turtle | 1074 | Caves | 14 | red | strategist |
| 627 | main | Full | Turtle | 1074 | Caves | 14 | blue | opponent |
| 628 | main | Full | Turtle | 1075 | Caves | 15 | red | strategist |
| 629 | main | Full | Turtle | 1075 | Caves | 15 | blue | strategist |
| 630 | main | Full | Turtle | 1076 | Caves | 16 | red | strategist |
| 631 | main | Full | Turtle | 1076 | Caves | 16 | blue | strategist |
| 632 | main | Full | Turtle | 1077 | Highlands | 7 | red | strategist |
| 633 | main | Full | Turtle | 1077 | Highlands | 7 | blue | opponent |
| 634 | main | Full | Turtle | 1078 | Highlands | 8 | red | strategist |
| 635 | main | Full | Turtle | 1078 | Highlands | 8 | blue | opponent |
| 636 | main | Full | Turtle | 1079 | Highlands | 9 | red | opponent |
| 637 | main | Full | Turtle | 1079 | Highlands | 9 | blue | strategist |
| 638 | main | Full | Turtle | 1080 | Highlands | 10 | red | opponent |
| 639 | main | Full | Turtle | 1080 | Highlands | 10 | blue | strategist |
| 640 | main | Full | Raider | 1001 | Contested | 9 | red | opponent |
| 641 | main | Full | Raider | 1001 | Contested | 9 | blue | strategist |
| 642 | main | Full | Raider | 1002 | Contested | 10 | red | strategist |
| 643 | main | Full | Raider | 1002 | Contested | 10 | blue | opponent |
| 644 | main | Full | Raider | 1003 | Contested | 11 | red | strategist |
| 645 | main | Full | Raider | 1003 | Contested | 11 | blue | strategist |
| 646 | main | Full | Raider | 1004 | Contested | 12 | red | strategist |
| 647 | main | Full | Raider | 1004 | Contested | 12 | blue | strategist |
| 648 | main | Full | Raider | 1005 | Contested | 13 | red | strategist |
| 649 | main | Full | Raider | 1005 | Contested | 13 | blue | strategist |
| 650 | main | Full | Raider | 1006 | Contested | 14 | red | strategist |
| 651 | main | Full | Raider | 1006 | Contested | 14 | blue | strategist |
| 652 | main | Full | Raider | 1007 | Contested | 15 | red | strategist |
| 653 | main | Full | Raider | 1007 | Contested | 15 | blue | strategist |
| 654 | main | Full | Raider | 1008 | Contested | 16 | red | strategist |
| 655 | main | Full | Raider | 1008 | Contested | 16 | blue | opponent |
| 656 | main | Full | Raider | 1009 | Open | 7 | red | strategist |
| 657 | main | Full | Raider | 1009 | Open | 7 | blue | strategist |
| 658 | main | Full | Raider | 1010 | Open | 8 | red | strategist |
| 659 | main | Full | Raider | 1010 | Open | 8 | blue | opponent |
| 660 | main | Full | Raider | 1011 | Open | 9 | red | strategist |
| 661 | main | Full | Raider | 1011 | Open | 9 | blue | strategist |
| 662 | main | Full | Raider | 1012 | Open | 10 | red | strategist |
| 663 | main | Full | Raider | 1012 | Open | 10 | blue | strategist |
| 664 | main | Full | Raider | 1013 | Open | 11 | red | strategist |
| 665 | main | Full | Raider | 1013 | Open | 11 | blue | strategist |
| 666 | main | Full | Raider | 1014 | Open | 12 | red | strategist |
| 667 | main | Full | Raider | 1014 | Open | 12 | blue | strategist |
| 668 | main | Full | Raider | 1015 | Open | 13 | red | strategist |
| 669 | main | Full | Raider | 1015 | Open | 13 | blue | strategist |
| 670 | main | Full | Raider | 1016 | Open | 14 | red | strategist |
| 671 | main | Full | Raider | 1016 | Open | 14 | blue | strategist |
| 672 | main | Full | Raider | 1017 | Open | 15 | red | strategist |
| 673 | main | Full | Raider | 1017 | Open | 15 | blue | strategist |
| 674 | main | Full | Raider | 1018 | Open | 16 | red | strategist |
| 675 | main | Full | Raider | 1018 | Open | 16 | blue | strategist |
| 676 | main | Full | Raider | 1019 | Caves | 7 | red | strategist |
| 677 | main | Full | Raider | 1019 | Caves | 7 | blue | opponent |
| 678 | main | Full | Raider | 1020 | Caves | 8 | red | strategist |
| 679 | main | Full | Raider | 1020 | Caves | 8 | blue | strategist |
| 680 | main | Full | Raider | 1021 | Caves | 9 | red | strategist |
| 681 | main | Full | Raider | 1021 | Caves | 9 | blue | opponent |
| 682 | main | Full | Raider | 1022 | Caves | 10 | red | strategist |
| 683 | main | Full | Raider | 1022 | Caves | 10 | blue | strategist |
| 684 | main | Full | Raider | 1023 | Caves | 11 | red | strategist |
| 685 | main | Full | Raider | 1023 | Caves | 11 | blue | strategist |
| 686 | main | Full | Raider | 1024 | Caves | 12 | red | opponent |
| 687 | main | Full | Raider | 1024 | Caves | 12 | blue | strategist |
| 688 | main | Full | Raider | 1025 | Caves | 13 | red | strategist |
| 689 | main | Full | Raider | 1025 | Caves | 13 | blue | opponent |
| 690 | main | Full | Raider | 1026 | Caves | 14 | red | strategist |
| 691 | main | Full | Raider | 1026 | Caves | 14 | blue | strategist |
| 692 | main | Full | Raider | 1027 | Caves | 15 | red | opponent |
| 693 | main | Full | Raider | 1027 | Caves | 15 | blue | strategist |
| 694 | main | Full | Raider | 1028 | Caves | 16 | red | strategist |
| 695 | main | Full | Raider | 1028 | Caves | 16 | blue | opponent |
| 696 | main | Full | Raider | 1029 | Highlands | 7 | red | strategist |
| 697 | main | Full | Raider | 1029 | Highlands | 7 | blue | strategist |
| 698 | main | Full | Raider | 1030 | Highlands | 8 | red | strategist |
| 699 | main | Full | Raider | 1030 | Highlands | 8 | blue | strategist |
| 700 | main | Full | Raider | 1031 | Highlands | 9 | red | opponent |
| 701 | main | Full | Raider | 1031 | Highlands | 9 | blue | strategist |
| 702 | main | Full | Raider | 1032 | Highlands | 10 | red | opponent |
| 703 | main | Full | Raider | 1032 | Highlands | 10 | blue | strategist |
| 704 | main | Full | Raider | 1033 | Highlands | 11 | red | strategist |
| 705 | main | Full | Raider | 1033 | Highlands | 11 | blue | strategist |
| 706 | main | Full | Raider | 1034 | Highlands | 12 | red | strategist |
| 707 | main | Full | Raider | 1034 | Highlands | 12 | blue | strategist |
| 708 | main | Full | Raider | 1035 | Highlands | 13 | red | strategist |
| 709 | main | Full | Raider | 1035 | Highlands | 13 | blue | strategist |
| 710 | main | Full | Raider | 1036 | Highlands | 14 | red | strategist |
| 711 | main | Full | Raider | 1036 | Highlands | 14 | blue | strategist |
| 712 | main | Full | Raider | 1037 | Highlands | 15 | red | strategist |
| 713 | main | Full | Raider | 1037 | Highlands | 15 | blue | strategist |
| 714 | main | Full | Raider | 1038 | Highlands | 16 | red | strategist |
| 715 | main | Full | Raider | 1038 | Highlands | 16 | blue | opponent |
| 716 | main | Full | Raider | 1039 | Contested | 7 | red | strategist |
| 717 | main | Full | Raider | 1039 | Contested | 7 | blue | strategist |
| 718 | main | Full | Raider | 1040 | Contested | 8 | red | strategist |
| 719 | main | Full | Raider | 1040 | Contested | 8 | blue | strategist |
| 720 | main | Full | Raider | 1041 | Contested | 9 | red | opponent |
| 721 | main | Full | Raider | 1041 | Contested | 9 | blue | opponent |
| 722 | main | Full | Raider | 1042 | Contested | 10 | red | strategist |
| 723 | main | Full | Raider | 1042 | Contested | 10 | blue | strategist |
| 724 | main | Full | Raider | 1043 | Contested | 11 | red | strategist |
| 725 | main | Full | Raider | 1043 | Contested | 11 | blue | strategist |
| 726 | main | Full | Raider | 1044 | Contested | 12 | red | opponent |
| 727 | main | Full | Raider | 1044 | Contested | 12 | blue | strategist |
| 728 | main | Full | Raider | 1045 | Contested | 13 | red | strategist |
| 729 | main | Full | Raider | 1045 | Contested | 13 | blue | strategist |
| 730 | main | Full | Raider | 1046 | Contested | 14 | red | strategist |
| 731 | main | Full | Raider | 1046 | Contested | 14 | blue | strategist |
| 732 | main | Full | Raider | 1047 | Contested | 15 | red | strategist |
| 733 | main | Full | Raider | 1047 | Contested | 15 | blue | opponent |
| 734 | main | Full | Raider | 1048 | Contested | 16 | red | strategist |
| 735 | main | Full | Raider | 1048 | Contested | 16 | blue | strategist |
| 736 | main | Full | Raider | 1049 | Open | 7 | red | strategist |
| 737 | main | Full | Raider | 1049 | Open | 7 | blue | strategist |
| 738 | main | Full | Raider | 1050 | Open | 8 | red | strategist |
| 739 | main | Full | Raider | 1050 | Open | 8 | blue | opponent |
| 740 | main | Full | Raider | 1051 | Open | 9 | red | strategist |
| 741 | main | Full | Raider | 1051 | Open | 9 | blue | strategist |
| 742 | main | Full | Raider | 1052 | Open | 10 | red | strategist |
| 743 | main | Full | Raider | 1052 | Open | 10 | blue | opponent |
| 744 | main | Full | Raider | 1053 | Open | 11 | red | strategist |
| 745 | main | Full | Raider | 1053 | Open | 11 | blue | opponent |
| 746 | main | Full | Raider | 1054 | Open | 12 | red | strategist |
| 747 | main | Full | Raider | 1054 | Open | 12 | blue | strategist |
| 748 | main | Full | Raider | 1055 | Open | 13 | red | strategist |
| 749 | main | Full | Raider | 1055 | Open | 13 | blue | strategist |
| 750 | main | Full | Raider | 1056 | Open | 14 | red | strategist |
| 751 | main | Full | Raider | 1056 | Open | 14 | blue | strategist |
| 752 | main | Full | Raider | 1057 | Open | 15 | red | opponent |
| 753 | main | Full | Raider | 1057 | Open | 15 | blue | opponent |
| 754 | main | Full | Raider | 1058 | Open | 16 | red | strategist |
| 755 | main | Full | Raider | 1058 | Open | 16 | blue | strategist |
| 756 | main | Full | Raider | 1059 | Caves | 7 | red | strategist |
| 757 | main | Full | Raider | 1059 | Caves | 7 | blue | opponent |
| 758 | main | Full | Raider | 1060 | Caves | 8 | red | strategist |
| 759 | main | Full | Raider | 1060 | Caves | 8 | blue | strategist |
| 760 | main | Full | Raider | 1061 | Caves | 9 | red | opponent |
| 761 | main | Full | Raider | 1061 | Caves | 9 | blue | opponent |
| 762 | main | Full | Raider | 1062 | Caves | 10 | red | opponent |
| 763 | main | Full | Raider | 1062 | Caves | 10 | blue | strategist |
| 764 | main | Full | Raider | 1063 | Caves | 11 | red | strategist |
| 765 | main | Full | Raider | 1063 | Caves | 11 | blue | opponent |
| 766 | main | Full | Raider | 1064 | Caves | 12 | red | strategist |
| 767 | main | Full | Raider | 1064 | Caves | 12 | blue | strategist |
| 768 | main | Full | Raider | 1065 | Caves | 13 | red | opponent |
| 769 | main | Full | Raider | 1065 | Caves | 13 | blue | opponent |
| 770 | main | Full | Raider | 1066 | Caves | 14 | red | strategist |
| 771 | main | Full | Raider | 1066 | Caves | 14 | blue | opponent |
| 772 | main | Full | Raider | 1067 | Caves | 15 | red | opponent |
| 773 | main | Full | Raider | 1067 | Caves | 15 | blue | strategist |
| 774 | main | Full | Raider | 1068 | Caves | 16 | red | strategist |
| 775 | main | Full | Raider | 1068 | Caves | 16 | blue | strategist |
| 776 | main | Full | Raider | 1069 | Highlands | 7 | red | strategist |
| 777 | main | Full | Raider | 1069 | Highlands | 7 | blue | strategist |
| 778 | main | Full | Raider | 1070 | Highlands | 8 | red | strategist |
| 779 | main | Full | Raider | 1070 | Highlands | 8 | blue | strategist |
| 780 | main | Full | Raider | 1071 | Highlands | 9 | red | strategist |
| 781 | main | Full | Raider | 1071 | Highlands | 9 | blue | strategist |
| 782 | main | Full | Raider | 1072 | Highlands | 10 | red | strategist |
| 783 | main | Full | Raider | 1072 | Highlands | 10 | blue | strategist |
| 784 | main | Full | Raider | 1073 | Highlands | 11 | red | opponent |
| 785 | main | Full | Raider | 1073 | Highlands | 11 | blue | strategist |
| 786 | main | Full | Raider | 1074 | Highlands | 12 | red | strategist |
| 787 | main | Full | Raider | 1074 | Highlands | 12 | blue | strategist |
| 788 | main | Full | Raider | 1075 | Highlands | 13 | red | strategist |
| 789 | main | Full | Raider | 1075 | Highlands | 13 | blue | strategist |
| 790 | main | Full | Raider | 1076 | Highlands | 14 | red | opponent |
| 791 | main | Full | Raider | 1076 | Highlands | 14 | blue | strategist |
| 792 | main | Full | Raider | 1077 | Highlands | 15 | red | strategist |
| 793 | main | Full | Raider | 1077 | Highlands | 15 | blue | strategist |
| 794 | main | Full | Raider | 1078 | Highlands | 16 | red | strategist |
| 795 | main | Full | Raider | 1078 | Highlands | 16 | blue | strategist |
| 796 | main | Full | Raider | 1079 | Contested | 7 | red | strategist |
| 797 | main | Full | Raider | 1079 | Contested | 7 | blue | opponent |
| 798 | main | Full | Raider | 1080 | Contested | 8 | red | strategist |
| 799 | main | Full | Raider | 1080 | Contested | 8 | blue | strategist |
| 800 | ablation | Learning off | Baseline | 1001 | Open | 7 | red | opponent |
| 801 | ablation | Learning off | Baseline | 1001 | Open | 7 | blue | strategist |
| 802 | ablation | Learning off | Baseline | 1002 | Open | 8 | red | strategist |
| 803 | ablation | Learning off | Baseline | 1002 | Open | 8 | blue | strategist |
| 804 | ablation | Learning off | Baseline | 1003 | Open | 9 | red | strategist |
| 805 | ablation | Learning off | Baseline | 1003 | Open | 9 | blue | opponent |
| 806 | ablation | Learning off | Baseline | 1004 | Open | 10 | red | opponent |
| 807 | ablation | Learning off | Baseline | 1004 | Open | 10 | blue | strategist |
| 808 | ablation | Learning off | Baseline | 1005 | Open | 11 | red | strategist |
| 809 | ablation | Learning off | Baseline | 1005 | Open | 11 | blue | strategist |
| 810 | ablation | Learning off | Baseline | 1006 | Open | 12 | red | opponent |
| 811 | ablation | Learning off | Baseline | 1006 | Open | 12 | blue | opponent |
| 812 | ablation | Learning off | Baseline | 1007 | Open | 13 | red | opponent |
| 813 | ablation | Learning off | Baseline | 1007 | Open | 13 | blue | strategist |
| 814 | ablation | Learning off | Baseline | 1008 | Open | 14 | red | strategist |
| 815 | ablation | Learning off | Baseline | 1008 | Open | 14 | blue | strategist |
| 816 | ablation | Learning off | Baseline | 1009 | Open | 15 | red | strategist |
| 817 | ablation | Learning off | Baseline | 1009 | Open | 15 | blue | strategist |
| 818 | ablation | Learning off | Baseline | 1010 | Open | 16 | red | strategist |
| 819 | ablation | Learning off | Baseline | 1010 | Open | 16 | blue | strategist |
| 820 | ablation | Learning off | Baseline | 1011 | Caves | 7 | red | strategist |
| 821 | ablation | Learning off | Baseline | 1011 | Caves | 7 | blue | opponent |
| 822 | ablation | Learning off | Baseline | 1012 | Caves | 8 | red | strategist |
| 823 | ablation | Learning off | Baseline | 1012 | Caves | 8 | blue | opponent |
| 824 | ablation | Learning off | Baseline | 1013 | Caves | 9 | red | strategist |
| 825 | ablation | Learning off | Baseline | 1013 | Caves | 9 | blue | opponent |
| 826 | ablation | Learning off | Baseline | 1014 | Caves | 10 | red | strategist |
| 827 | ablation | Learning off | Baseline | 1014 | Caves | 10 | blue | strategist |
| 828 | ablation | Learning off | Baseline | 1015 | Caves | 11 | red | opponent |
| 829 | ablation | Learning off | Baseline | 1015 | Caves | 11 | blue | opponent |
| 830 | ablation | Learning off | Baseline | 1016 | Caves | 12 | red | opponent |
| 831 | ablation | Learning off | Baseline | 1016 | Caves | 12 | blue | strategist |
| 832 | ablation | Learning off | Baseline | 1017 | Caves | 13 | red | opponent |
| 833 | ablation | Learning off | Baseline | 1017 | Caves | 13 | blue | strategist |
| 834 | ablation | Learning off | Baseline | 1018 | Caves | 14 | red | opponent |
| 835 | ablation | Learning off | Baseline | 1018 | Caves | 14 | blue | opponent |
| 836 | ablation | Learning off | Baseline | 1019 | Caves | 15 | red | strategist |
| 837 | ablation | Learning off | Baseline | 1019 | Caves | 15 | blue | opponent |
| 838 | ablation | Learning off | Baseline | 1020 | Caves | 16 | red | strategist |
| 839 | ablation | Learning off | Baseline | 1020 | Caves | 16 | blue | strategist |
| 840 | ablation | Learning off | Baseline | 1021 | Highlands | 7 | red | opponent |
| 841 | ablation | Learning off | Baseline | 1021 | Highlands | 7 | blue | opponent |
| 842 | ablation | Learning off | Baseline | 1022 | Highlands | 8 | red | strategist |
| 843 | ablation | Learning off | Baseline | 1022 | Highlands | 8 | blue | strategist |
| 844 | ablation | Learning off | Baseline | 1023 | Highlands | 9 | red | opponent |
| 845 | ablation | Learning off | Baseline | 1023 | Highlands | 9 | blue | strategist |
| 846 | ablation | Learning off | Baseline | 1024 | Highlands | 10 | red | opponent |
| 847 | ablation | Learning off | Baseline | 1024 | Highlands | 10 | blue | opponent |
| 848 | ablation | Learning off | Baseline | 1025 | Highlands | 11 | red | opponent |
| 849 | ablation | Learning off | Baseline | 1025 | Highlands | 11 | blue | strategist |
| 850 | ablation | Learning off | Baseline | 1026 | Highlands | 12 | red | strategist |
| 851 | ablation | Learning off | Baseline | 1026 | Highlands | 12 | blue | opponent |
| 852 | ablation | Learning off | Baseline | 1027 | Highlands | 13 | red | opponent |
| 853 | ablation | Learning off | Baseline | 1027 | Highlands | 13 | blue | opponent |
| 854 | ablation | Learning off | Baseline | 1028 | Highlands | 14 | red | strategist |
| 855 | ablation | Learning off | Baseline | 1028 | Highlands | 14 | blue | strategist |
| 856 | ablation | Learning off | Baseline | 1029 | Highlands | 15 | red | opponent |
| 857 | ablation | Learning off | Baseline | 1029 | Highlands | 15 | blue | strategist |
| 858 | ablation | Learning off | Baseline | 1030 | Highlands | 16 | red | strategist |
| 859 | ablation | Learning off | Baseline | 1030 | Highlands | 16 | blue | opponent |
| 860 | ablation | Learning off | Baseline | 1031 | Contested | 7 | red | opponent |
| 861 | ablation | Learning off | Baseline | 1031 | Contested | 7 | blue | opponent |
| 862 | ablation | Learning off | Baseline | 1032 | Contested | 8 | red | opponent |
| 863 | ablation | Learning off | Baseline | 1032 | Contested | 8 | blue | opponent |
| 864 | ablation | Learning off | Baseline | 1033 | Contested | 9 | red | opponent |
| 865 | ablation | Learning off | Baseline | 1033 | Contested | 9 | blue | opponent |
| 866 | ablation | Learning off | Baseline | 1034 | Contested | 10 | red | opponent |
| 867 | ablation | Learning off | Baseline | 1034 | Contested | 10 | blue | opponent |
| 868 | ablation | Learning off | Baseline | 1035 | Contested | 11 | red | opponent |
| 869 | ablation | Learning off | Baseline | 1035 | Contested | 11 | blue | opponent |
| 870 | ablation | Learning off | Baseline | 1036 | Contested | 12 | red | opponent |
| 871 | ablation | Learning off | Baseline | 1036 | Contested | 12 | blue | strategist |
| 872 | ablation | Learning off | Baseline | 1037 | Contested | 13 | red | opponent |
| 873 | ablation | Learning off | Baseline | 1037 | Contested | 13 | blue | opponent |
| 874 | ablation | Learning off | Baseline | 1038 | Contested | 14 | red | opponent |
| 875 | ablation | Learning off | Baseline | 1038 | Contested | 14 | blue | strategist |
| 876 | ablation | Learning off | Baseline | 1039 | Contested | 15 | red | opponent |
| 877 | ablation | Learning off | Baseline | 1039 | Contested | 15 | blue | strategist |
| 878 | ablation | Learning off | Baseline | 1040 | Contested | 16 | red | opponent |
| 879 | ablation | Learning off | Baseline | 1040 | Contested | 16 | blue | strategist |
| 880 | ablation | Learning off | Rush | 1001 | Open | 15 | red | opponent |
| 881 | ablation | Learning off | Rush | 1001 | Open | 15 | blue | strategist |
| 882 | ablation | Learning off | Rush | 1002 | Open | 16 | red | strategist |
| 883 | ablation | Learning off | Rush | 1002 | Open | 16 | blue | opponent |
| 884 | ablation | Learning off | Rush | 1003 | Caves | 7 | red | strategist |
| 885 | ablation | Learning off | Rush | 1003 | Caves | 7 | blue | strategist |
| 886 | ablation | Learning off | Rush | 1004 | Caves | 8 | red | opponent |
| 887 | ablation | Learning off | Rush | 1004 | Caves | 8 | blue | strategist |
| 888 | ablation | Learning off | Rush | 1005 | Caves | 9 | red | strategist |
| 889 | ablation | Learning off | Rush | 1005 | Caves | 9 | blue | strategist |
| 890 | ablation | Learning off | Rush | 1006 | Caves | 10 | red | opponent |
| 891 | ablation | Learning off | Rush | 1006 | Caves | 10 | blue | strategist |
| 892 | ablation | Learning off | Rush | 1007 | Caves | 11 | red | strategist |
| 893 | ablation | Learning off | Rush | 1007 | Caves | 11 | blue | strategist |
| 894 | ablation | Learning off | Rush | 1008 | Caves | 12 | red | opponent |
| 895 | ablation | Learning off | Rush | 1008 | Caves | 12 | blue | strategist |
| 896 | ablation | Learning off | Rush | 1009 | Caves | 13 | red | strategist |
| 897 | ablation | Learning off | Rush | 1009 | Caves | 13 | blue | strategist |
| 898 | ablation | Learning off | Rush | 1010 | Caves | 14 | red | strategist |
| 899 | ablation | Learning off | Rush | 1010 | Caves | 14 | blue | strategist |
| 900 | ablation | Learning off | Rush | 1011 | Caves | 15 | red | opponent |
| 901 | ablation | Learning off | Rush | 1011 | Caves | 15 | blue | strategist |
| 902 | ablation | Learning off | Rush | 1012 | Caves | 16 | red | strategist |
| 903 | ablation | Learning off | Rush | 1012 | Caves | 16 | blue | strategist |
| 904 | ablation | Learning off | Rush | 1013 | Highlands | 7 | red | strategist |
| 905 | ablation | Learning off | Rush | 1013 | Highlands | 7 | blue | opponent |
| 906 | ablation | Learning off | Rush | 1014 | Highlands | 8 | red | strategist |
| 907 | ablation | Learning off | Rush | 1014 | Highlands | 8 | blue | strategist |
| 908 | ablation | Learning off | Rush | 1015 | Highlands | 9 | red | strategist |
| 909 | ablation | Learning off | Rush | 1015 | Highlands | 9 | blue | strategist |
| 910 | ablation | Learning off | Rush | 1016 | Highlands | 10 | red | strategist |
| 911 | ablation | Learning off | Rush | 1016 | Highlands | 10 | blue | strategist |
| 912 | ablation | Learning off | Rush | 1017 | Highlands | 11 | red | opponent |
| 913 | ablation | Learning off | Rush | 1017 | Highlands | 11 | blue | strategist |
| 914 | ablation | Learning off | Rush | 1018 | Highlands | 12 | red | strategist |
| 915 | ablation | Learning off | Rush | 1018 | Highlands | 12 | blue | strategist |
| 916 | ablation | Learning off | Rush | 1019 | Highlands | 13 | red | strategist |
| 917 | ablation | Learning off | Rush | 1019 | Highlands | 13 | blue | strategist |
| 918 | ablation | Learning off | Rush | 1020 | Highlands | 14 | red | opponent |
| 919 | ablation | Learning off | Rush | 1020 | Highlands | 14 | blue | strategist |
| 920 | ablation | Learning off | Rush | 1021 | Highlands | 15 | red | opponent |
| 921 | ablation | Learning off | Rush | 1021 | Highlands | 15 | blue | strategist |
| 922 | ablation | Learning off | Rush | 1022 | Highlands | 16 | red | opponent |
| 923 | ablation | Learning off | Rush | 1022 | Highlands | 16 | blue | strategist |
| 924 | ablation | Learning off | Rush | 1023 | Contested | 7 | red | strategist |
| 925 | ablation | Learning off | Rush | 1023 | Contested | 7 | blue | strategist |
| 926 | ablation | Learning off | Rush | 1024 | Contested | 8 | red | strategist |
| 927 | ablation | Learning off | Rush | 1024 | Contested | 8 | blue | strategist |
| 928 | ablation | Learning off | Rush | 1025 | Contested | 9 | red | strategist |
| 929 | ablation | Learning off | Rush | 1025 | Contested | 9 | blue | strategist |
| 930 | ablation | Learning off | Rush | 1026 | Contested | 10 | red | opponent |
| 931 | ablation | Learning off | Rush | 1026 | Contested | 10 | blue | opponent |
| 932 | ablation | Learning off | Rush | 1027 | Contested | 11 | red | strategist |
| 933 | ablation | Learning off | Rush | 1027 | Contested | 11 | blue | strategist |
| 934 | ablation | Learning off | Rush | 1028 | Contested | 12 | red | strategist |
| 935 | ablation | Learning off | Rush | 1028 | Contested | 12 | blue | strategist |
| 936 | ablation | Learning off | Rush | 1029 | Contested | 13 | red | strategist |
| 937 | ablation | Learning off | Rush | 1029 | Contested | 13 | blue | opponent |
| 938 | ablation | Learning off | Rush | 1030 | Contested | 14 | red | strategist |
| 939 | ablation | Learning off | Rush | 1030 | Contested | 14 | blue | strategist |
| 940 | ablation | Learning off | Rush | 1031 | Contested | 15 | red | strategist |
| 941 | ablation | Learning off | Rush | 1031 | Contested | 15 | blue | strategist |
| 942 | ablation | Learning off | Rush | 1032 | Contested | 16 | red | strategist |
| 943 | ablation | Learning off | Rush | 1032 | Contested | 16 | blue | strategist |
| 944 | ablation | Learning off | Rush | 1033 | Open | 7 | red | strategist |
| 945 | ablation | Learning off | Rush | 1033 | Open | 7 | blue | strategist |
| 946 | ablation | Learning off | Rush | 1034 | Open | 8 | red | strategist |
| 947 | ablation | Learning off | Rush | 1034 | Open | 8 | blue | strategist |
| 948 | ablation | Learning off | Rush | 1035 | Open | 9 | red | strategist |
| 949 | ablation | Learning off | Rush | 1035 | Open | 9 | blue | strategist |
| 950 | ablation | Learning off | Rush | 1036 | Open | 10 | red | strategist |
| 951 | ablation | Learning off | Rush | 1036 | Open | 10 | blue | strategist |
| 952 | ablation | Learning off | Rush | 1037 | Open | 11 | red | strategist |
| 953 | ablation | Learning off | Rush | 1037 | Open | 11 | blue | strategist |
| 954 | ablation | Learning off | Rush | 1038 | Open | 12 | red | strategist |
| 955 | ablation | Learning off | Rush | 1038 | Open | 12 | blue | strategist |
| 956 | ablation | Learning off | Rush | 1039 | Open | 13 | red | strategist |
| 957 | ablation | Learning off | Rush | 1039 | Open | 13 | blue | strategist |
| 958 | ablation | Learning off | Rush | 1040 | Open | 14 | red | strategist |
| 959 | ablation | Learning off | Rush | 1040 | Open | 14 | blue | opponent |
| 960 | ablation | Learning off | Economy | 1001 | Caves | 13 | red | opponent |
| 961 | ablation | Learning off | Economy | 1001 | Caves | 13 | blue | strategist |
| 962 | ablation | Learning off | Economy | 1002 | Caves | 14 | red | strategist |
| 963 | ablation | Learning off | Economy | 1002 | Caves | 14 | blue | opponent |
| 964 | ablation | Learning off | Economy | 1003 | Caves | 15 | red | strategist |
| 965 | ablation | Learning off | Economy | 1003 | Caves | 15 | blue | opponent |
| 966 | ablation | Learning off | Economy | 1004 | Caves | 16 | red | strategist |
| 967 | ablation | Learning off | Economy | 1004 | Caves | 16 | blue | opponent |
| 968 | ablation | Learning off | Economy | 1005 | Highlands | 7 | red | strategist |
| 969 | ablation | Learning off | Economy | 1005 | Highlands | 7 | blue | opponent |
| 970 | ablation | Learning off | Economy | 1006 | Highlands | 8 | red | opponent |
| 971 | ablation | Learning off | Economy | 1006 | Highlands | 8 | blue | opponent |
| 972 | ablation | Learning off | Economy | 1007 | Highlands | 9 | red | strategist |
| 973 | ablation | Learning off | Economy | 1007 | Highlands | 9 | blue | strategist |
| 974 | ablation | Learning off | Economy | 1008 | Highlands | 10 | red | opponent |
| 975 | ablation | Learning off | Economy | 1008 | Highlands | 10 | blue | strategist |
| 976 | ablation | Learning off | Economy | 1009 | Highlands | 11 | red | opponent |
| 977 | ablation | Learning off | Economy | 1009 | Highlands | 11 | blue | strategist |
| 978 | ablation | Learning off | Economy | 1010 | Highlands | 12 | red | strategist |
| 979 | ablation | Learning off | Economy | 1010 | Highlands | 12 | blue | strategist |
| 980 | ablation | Learning off | Economy | 1011 | Highlands | 13 | red | opponent |
| 981 | ablation | Learning off | Economy | 1011 | Highlands | 13 | blue | strategist |
| 982 | ablation | Learning off | Economy | 1012 | Highlands | 14 | red | opponent |
| 983 | ablation | Learning off | Economy | 1012 | Highlands | 14 | blue | opponent |
| 984 | ablation | Learning off | Economy | 1013 | Highlands | 15 | red | opponent |
| 985 | ablation | Learning off | Economy | 1013 | Highlands | 15 | blue | opponent |
| 986 | ablation | Learning off | Economy | 1014 | Highlands | 16 | red | opponent |
| 987 | ablation | Learning off | Economy | 1014 | Highlands | 16 | blue | strategist |
| 988 | ablation | Learning off | Economy | 1015 | Contested | 7 | red | strategist |
| 989 | ablation | Learning off | Economy | 1015 | Contested | 7 | blue | opponent |
| 990 | ablation | Learning off | Economy | 1016 | Contested | 8 | red | opponent |
| 991 | ablation | Learning off | Economy | 1016 | Contested | 8 | blue | strategist |
| 992 | ablation | Learning off | Economy | 1017 | Contested | 9 | red | strategist |
| 993 | ablation | Learning off | Economy | 1017 | Contested | 9 | blue | opponent |
| 994 | ablation | Learning off | Economy | 1018 | Contested | 10 | red | strategist |
| 995 | ablation | Learning off | Economy | 1018 | Contested | 10 | blue | strategist |
| 996 | ablation | Learning off | Economy | 1019 | Contested | 11 | red | strategist |
| 997 | ablation | Learning off | Economy | 1019 | Contested | 11 | blue | strategist |
| 998 | ablation | Learning off | Economy | 1020 | Contested | 12 | red | strategist |
| 999 | ablation | Learning off | Economy | 1020 | Contested | 12 | blue | strategist |
| 1000 | ablation | Learning off | Economy | 1021 | Contested | 13 | red | opponent |
| 1001 | ablation | Learning off | Economy | 1021 | Contested | 13 | blue | strategist |
| 1002 | ablation | Learning off | Economy | 1022 | Contested | 14 | red | strategist |
| 1003 | ablation | Learning off | Economy | 1022 | Contested | 14 | blue | opponent |
| 1004 | ablation | Learning off | Economy | 1023 | Contested | 15 | red | opponent |
| 1005 | ablation | Learning off | Economy | 1023 | Contested | 15 | blue | strategist |
| 1006 | ablation | Learning off | Economy | 1024 | Contested | 16 | red | opponent |
| 1007 | ablation | Learning off | Economy | 1024 | Contested | 16 | blue | opponent |
| 1008 | ablation | Learning off | Economy | 1025 | Open | 7 | red | opponent |
| 1009 | ablation | Learning off | Economy | 1025 | Open | 7 | blue | opponent |
| 1010 | ablation | Learning off | Economy | 1026 | Open | 8 | red | strategist |
| 1011 | ablation | Learning off | Economy | 1026 | Open | 8 | blue | opponent |
| 1012 | ablation | Learning off | Economy | 1027 | Open | 9 | red | strategist |
| 1013 | ablation | Learning off | Economy | 1027 | Open | 9 | blue | opponent |
| 1014 | ablation | Learning off | Economy | 1028 | Open | 10 | red | opponent |
| 1015 | ablation | Learning off | Economy | 1028 | Open | 10 | blue | opponent |
| 1016 | ablation | Learning off | Economy | 1029 | Open | 11 | red | opponent |
| 1017 | ablation | Learning off | Economy | 1029 | Open | 11 | blue | opponent |
| 1018 | ablation | Learning off | Economy | 1030 | Open | 12 | red | opponent |
| 1019 | ablation | Learning off | Economy | 1030 | Open | 12 | blue | opponent |
| 1020 | ablation | Learning off | Economy | 1031 | Open | 13 | red | opponent |
| 1021 | ablation | Learning off | Economy | 1031 | Open | 13 | blue | opponent |
| 1022 | ablation | Learning off | Economy | 1032 | Open | 14 | red | opponent |
| 1023 | ablation | Learning off | Economy | 1032 | Open | 14 | blue | strategist |
| 1024 | ablation | Learning off | Economy | 1033 | Open | 15 | red | strategist |
| 1025 | ablation | Learning off | Economy | 1033 | Open | 15 | blue | opponent |
| 1026 | ablation | Learning off | Economy | 1034 | Open | 16 | red | opponent |
| 1027 | ablation | Learning off | Economy | 1034 | Open | 16 | blue | opponent |
| 1028 | ablation | Learning off | Economy | 1035 | Caves | 7 | red | strategist |
| 1029 | ablation | Learning off | Economy | 1035 | Caves | 7 | blue | opponent |
| 1030 | ablation | Learning off | Economy | 1036 | Caves | 8 | red | opponent |
| 1031 | ablation | Learning off | Economy | 1036 | Caves | 8 | blue | opponent |
| 1032 | ablation | Learning off | Economy | 1037 | Caves | 9 | red | opponent |
| 1033 | ablation | Learning off | Economy | 1037 | Caves | 9 | blue | opponent |
| 1034 | ablation | Learning off | Economy | 1038 | Caves | 10 | red | opponent |
| 1035 | ablation | Learning off | Economy | 1038 | Caves | 10 | blue | opponent |
| 1036 | ablation | Learning off | Economy | 1039 | Caves | 11 | red | opponent |
| 1037 | ablation | Learning off | Economy | 1039 | Caves | 11 | blue | strategist |
| 1038 | ablation | Learning off | Economy | 1040 | Caves | 12 | red | strategist |
| 1039 | ablation | Learning off | Economy | 1040 | Caves | 12 | blue | opponent |
| 1040 | ablation | Autonomous | Baseline | 1001 | Open | 7 | red | opponent |
| 1041 | ablation | Autonomous | Baseline | 1001 | Open | 7 | blue | strategist |
| 1042 | ablation | Autonomous | Baseline | 1002 | Open | 8 | red | strategist |
| 1043 | ablation | Autonomous | Baseline | 1002 | Open | 8 | blue | strategist |
| 1044 | ablation | Autonomous | Baseline | 1003 | Open | 9 | red | strategist |
| 1045 | ablation | Autonomous | Baseline | 1003 | Open | 9 | blue | opponent |
| 1046 | ablation | Autonomous | Baseline | 1004 | Open | 10 | red | opponent |
| 1047 | ablation | Autonomous | Baseline | 1004 | Open | 10 | blue | strategist |
| 1048 | ablation | Autonomous | Baseline | 1005 | Open | 11 | red | strategist |
| 1049 | ablation | Autonomous | Baseline | 1005 | Open | 11 | blue | strategist |
| 1050 | ablation | Autonomous | Baseline | 1006 | Open | 12 | red | strategist |
| 1051 | ablation | Autonomous | Baseline | 1006 | Open | 12 | blue | opponent |
| 1052 | ablation | Autonomous | Baseline | 1007 | Open | 13 | red | opponent |
| 1053 | ablation | Autonomous | Baseline | 1007 | Open | 13 | blue | strategist |
| 1054 | ablation | Autonomous | Baseline | 1008 | Open | 14 | red | strategist |
| 1055 | ablation | Autonomous | Baseline | 1008 | Open | 14 | blue | strategist |
| 1056 | ablation | Autonomous | Baseline | 1009 | Open | 15 | red | strategist |
| 1057 | ablation | Autonomous | Baseline | 1009 | Open | 15 | blue | strategist |
| 1058 | ablation | Autonomous | Baseline | 1010 | Open | 16 | red | opponent |
| 1059 | ablation | Autonomous | Baseline | 1010 | Open | 16 | blue | strategist |
| 1060 | ablation | Autonomous | Baseline | 1011 | Caves | 7 | red | strategist |
| 1061 | ablation | Autonomous | Baseline | 1011 | Caves | 7 | blue | opponent |
| 1062 | ablation | Autonomous | Baseline | 1012 | Caves | 8 | red | strategist |
| 1063 | ablation | Autonomous | Baseline | 1012 | Caves | 8 | blue | opponent |
| 1064 | ablation | Autonomous | Baseline | 1013 | Caves | 9 | red | strategist |
| 1065 | ablation | Autonomous | Baseline | 1013 | Caves | 9 | blue | opponent |
| 1066 | ablation | Autonomous | Baseline | 1014 | Caves | 10 | red | strategist |
| 1067 | ablation | Autonomous | Baseline | 1014 | Caves | 10 | blue | strategist |
| 1068 | ablation | Autonomous | Baseline | 1015 | Caves | 11 | red | opponent |
| 1069 | ablation | Autonomous | Baseline | 1015 | Caves | 11 | blue | strategist |
| 1070 | ablation | Autonomous | Baseline | 1016 | Caves | 12 | red | opponent |
| 1071 | ablation | Autonomous | Baseline | 1016 | Caves | 12 | blue | strategist |
| 1072 | ablation | Autonomous | Baseline | 1017 | Caves | 13 | red | opponent |
| 1073 | ablation | Autonomous | Baseline | 1017 | Caves | 13 | blue | opponent |
| 1074 | ablation | Autonomous | Baseline | 1018 | Caves | 14 | red | strategist |
| 1075 | ablation | Autonomous | Baseline | 1018 | Caves | 14 | blue | opponent |
| 1076 | ablation | Autonomous | Baseline | 1019 | Caves | 15 | red | strategist |
| 1077 | ablation | Autonomous | Baseline | 1019 | Caves | 15 | blue | opponent |
| 1078 | ablation | Autonomous | Baseline | 1020 | Caves | 16 | red | strategist |
| 1079 | ablation | Autonomous | Baseline | 1020 | Caves | 16 | blue | strategist |
| 1080 | ablation | Autonomous | Baseline | 1021 | Highlands | 7 | red | opponent |
| 1081 | ablation | Autonomous | Baseline | 1021 | Highlands | 7 | blue | opponent |
| 1082 | ablation | Autonomous | Baseline | 1022 | Highlands | 8 | red | strategist |
| 1083 | ablation | Autonomous | Baseline | 1022 | Highlands | 8 | blue | opponent |
| 1084 | ablation | Autonomous | Baseline | 1023 | Highlands | 9 | red | strategist |
| 1085 | ablation | Autonomous | Baseline | 1023 | Highlands | 9 | blue | strategist |
| 1086 | ablation | Autonomous | Baseline | 1024 | Highlands | 10 | red | opponent |
| 1087 | ablation | Autonomous | Baseline | 1024 | Highlands | 10 | blue | strategist |
| 1088 | ablation | Autonomous | Baseline | 1025 | Highlands | 11 | red | opponent |
| 1089 | ablation | Autonomous | Baseline | 1025 | Highlands | 11 | blue | strategist |
| 1090 | ablation | Autonomous | Baseline | 1026 | Highlands | 12 | red | opponent |
| 1091 | ablation | Autonomous | Baseline | 1026 | Highlands | 12 | blue | strategist |
| 1092 | ablation | Autonomous | Baseline | 1027 | Highlands | 13 | red | strategist |
| 1093 | ablation | Autonomous | Baseline | 1027 | Highlands | 13 | blue | opponent |
| 1094 | ablation | Autonomous | Baseline | 1028 | Highlands | 14 | red | strategist |
| 1095 | ablation | Autonomous | Baseline | 1028 | Highlands | 14 | blue | opponent |
| 1096 | ablation | Autonomous | Baseline | 1029 | Highlands | 15 | red | opponent |
| 1097 | ablation | Autonomous | Baseline | 1029 | Highlands | 15 | blue | strategist |
| 1098 | ablation | Autonomous | Baseline | 1030 | Highlands | 16 | red | opponent |
| 1099 | ablation | Autonomous | Baseline | 1030 | Highlands | 16 | blue | strategist |
| 1100 | ablation | Autonomous | Baseline | 1031 | Contested | 7 | red | opponent |
| 1101 | ablation | Autonomous | Baseline | 1031 | Contested | 7 | blue | opponent |
| 1102 | ablation | Autonomous | Baseline | 1032 | Contested | 8 | red | opponent |
| 1103 | ablation | Autonomous | Baseline | 1032 | Contested | 8 | blue | opponent |
| 1104 | ablation | Autonomous | Baseline | 1033 | Contested | 9 | red | strategist |
| 1105 | ablation | Autonomous | Baseline | 1033 | Contested | 9 | blue | opponent |
| 1106 | ablation | Autonomous | Baseline | 1034 | Contested | 10 | red | opponent |
| 1107 | ablation | Autonomous | Baseline | 1034 | Contested | 10 | blue | opponent |
| 1108 | ablation | Autonomous | Baseline | 1035 | Contested | 11 | red | strategist |
| 1109 | ablation | Autonomous | Baseline | 1035 | Contested | 11 | blue | opponent |
| 1110 | ablation | Autonomous | Baseline | 1036 | Contested | 12 | red | opponent |
| 1111 | ablation | Autonomous | Baseline | 1036 | Contested | 12 | blue | strategist |
| 1112 | ablation | Autonomous | Baseline | 1037 | Contested | 13 | red | opponent |
| 1113 | ablation | Autonomous | Baseline | 1037 | Contested | 13 | blue | strategist |
| 1114 | ablation | Autonomous | Baseline | 1038 | Contested | 14 | red | opponent |
| 1115 | ablation | Autonomous | Baseline | 1038 | Contested | 14 | blue | strategist |
| 1116 | ablation | Autonomous | Baseline | 1039 | Contested | 15 | red | opponent |
| 1117 | ablation | Autonomous | Baseline | 1039 | Contested | 15 | blue | strategist |
| 1118 | ablation | Autonomous | Baseline | 1040 | Contested | 16 | red | opponent |
| 1119 | ablation | Autonomous | Baseline | 1040 | Contested | 16 | blue | strategist |
| 1120 | ablation | Autonomous | Rush | 1001 | Open | 15 | red | opponent |
| 1121 | ablation | Autonomous | Rush | 1001 | Open | 15 | blue | opponent |
| 1122 | ablation | Autonomous | Rush | 1002 | Open | 16 | red | strategist |
| 1123 | ablation | Autonomous | Rush | 1002 | Open | 16 | blue | opponent |
| 1124 | ablation | Autonomous | Rush | 1003 | Caves | 7 | red | strategist |
| 1125 | ablation | Autonomous | Rush | 1003 | Caves | 7 | blue | strategist |
| 1126 | ablation | Autonomous | Rush | 1004 | Caves | 8 | red | opponent |
| 1127 | ablation | Autonomous | Rush | 1004 | Caves | 8 | blue | strategist |
| 1128 | ablation | Autonomous | Rush | 1005 | Caves | 9 | red | strategist |
| 1129 | ablation | Autonomous | Rush | 1005 | Caves | 9 | blue | opponent |
| 1130 | ablation | Autonomous | Rush | 1006 | Caves | 10 | red | opponent |
| 1131 | ablation | Autonomous | Rush | 1006 | Caves | 10 | blue | strategist |
| 1132 | ablation | Autonomous | Rush | 1007 | Caves | 11 | red | strategist |
| 1133 | ablation | Autonomous | Rush | 1007 | Caves | 11 | blue | strategist |
| 1134 | ablation | Autonomous | Rush | 1008 | Caves | 12 | red | opponent |
| 1135 | ablation | Autonomous | Rush | 1008 | Caves | 12 | blue | strategist |
| 1136 | ablation | Autonomous | Rush | 1009 | Caves | 13 | red | strategist |
| 1137 | ablation | Autonomous | Rush | 1009 | Caves | 13 | blue | strategist |
| 1138 | ablation | Autonomous | Rush | 1010 | Caves | 14 | red | strategist |
| 1139 | ablation | Autonomous | Rush | 1010 | Caves | 14 | blue | opponent |
| 1140 | ablation | Autonomous | Rush | 1011 | Caves | 15 | red | strategist |
| 1141 | ablation | Autonomous | Rush | 1011 | Caves | 15 | blue | strategist |
| 1142 | ablation | Autonomous | Rush | 1012 | Caves | 16 | red | strategist |
| 1143 | ablation | Autonomous | Rush | 1012 | Caves | 16 | blue | strategist |
| 1144 | ablation | Autonomous | Rush | 1013 | Highlands | 7 | red | strategist |
| 1145 | ablation | Autonomous | Rush | 1013 | Highlands | 7 | blue | strategist |
| 1146 | ablation | Autonomous | Rush | 1014 | Highlands | 8 | red | strategist |
| 1147 | ablation | Autonomous | Rush | 1014 | Highlands | 8 | blue | strategist |
| 1148 | ablation | Autonomous | Rush | 1015 | Highlands | 9 | red | strategist |
| 1149 | ablation | Autonomous | Rush | 1015 | Highlands | 9 | blue | strategist |
| 1150 | ablation | Autonomous | Rush | 1016 | Highlands | 10 | red | strategist |
| 1151 | ablation | Autonomous | Rush | 1016 | Highlands | 10 | blue | strategist |
| 1152 | ablation | Autonomous | Rush | 1017 | Highlands | 11 | red | opponent |
| 1153 | ablation | Autonomous | Rush | 1017 | Highlands | 11 | blue | strategist |
| 1154 | ablation | Autonomous | Rush | 1018 | Highlands | 12 | red | strategist |
| 1155 | ablation | Autonomous | Rush | 1018 | Highlands | 12 | blue | strategist |
| 1156 | ablation | Autonomous | Rush | 1019 | Highlands | 13 | red | strategist |
| 1157 | ablation | Autonomous | Rush | 1019 | Highlands | 13 | blue | strategist |
| 1158 | ablation | Autonomous | Rush | 1020 | Highlands | 14 | red | strategist |
| 1159 | ablation | Autonomous | Rush | 1020 | Highlands | 14 | blue | strategist |
| 1160 | ablation | Autonomous | Rush | 1021 | Highlands | 15 | red | opponent |
| 1161 | ablation | Autonomous | Rush | 1021 | Highlands | 15 | blue | strategist |
| 1162 | ablation | Autonomous | Rush | 1022 | Highlands | 16 | red | strategist |
| 1163 | ablation | Autonomous | Rush | 1022 | Highlands | 16 | blue | strategist |
| 1164 | ablation | Autonomous | Rush | 1023 | Contested | 7 | red | strategist |
| 1165 | ablation | Autonomous | Rush | 1023 | Contested | 7 | blue | strategist |
| 1166 | ablation | Autonomous | Rush | 1024 | Contested | 8 | red | strategist |
| 1167 | ablation | Autonomous | Rush | 1024 | Contested | 8 | blue | strategist |
| 1168 | ablation | Autonomous | Rush | 1025 | Contested | 9 | red | strategist |
| 1169 | ablation | Autonomous | Rush | 1025 | Contested | 9 | blue | strategist |
| 1170 | ablation | Autonomous | Rush | 1026 | Contested | 10 | red | opponent |
| 1171 | ablation | Autonomous | Rush | 1026 | Contested | 10 | blue | opponent |
| 1172 | ablation | Autonomous | Rush | 1027 | Contested | 11 | red | strategist |
| 1173 | ablation | Autonomous | Rush | 1027 | Contested | 11 | blue | strategist |
| 1174 | ablation | Autonomous | Rush | 1028 | Contested | 12 | red | strategist |
| 1175 | ablation | Autonomous | Rush | 1028 | Contested | 12 | blue | strategist |
| 1176 | ablation | Autonomous | Rush | 1029 | Contested | 13 | red | strategist |
| 1177 | ablation | Autonomous | Rush | 1029 | Contested | 13 | blue | opponent |
| 1178 | ablation | Autonomous | Rush | 1030 | Contested | 14 | red | strategist |
| 1179 | ablation | Autonomous | Rush | 1030 | Contested | 14 | blue | strategist |
| 1180 | ablation | Autonomous | Rush | 1031 | Contested | 15 | red | strategist |
| 1181 | ablation | Autonomous | Rush | 1031 | Contested | 15 | blue | strategist |
| 1182 | ablation | Autonomous | Rush | 1032 | Contested | 16 | red | strategist |
| 1183 | ablation | Autonomous | Rush | 1032 | Contested | 16 | blue | strategist |
| 1184 | ablation | Autonomous | Rush | 1033 | Open | 7 | red | strategist |
| 1185 | ablation | Autonomous | Rush | 1033 | Open | 7 | blue | strategist |
| 1186 | ablation | Autonomous | Rush | 1034 | Open | 8 | red | strategist |
| 1187 | ablation | Autonomous | Rush | 1034 | Open | 8 | blue | strategist |
| 1188 | ablation | Autonomous | Rush | 1035 | Open | 9 | red | strategist |
| 1189 | ablation | Autonomous | Rush | 1035 | Open | 9 | blue | strategist |
| 1190 | ablation | Autonomous | Rush | 1036 | Open | 10 | red | strategist |
| 1191 | ablation | Autonomous | Rush | 1036 | Open | 10 | blue | strategist |
| 1192 | ablation | Autonomous | Rush | 1037 | Open | 11 | red | strategist |
| 1193 | ablation | Autonomous | Rush | 1037 | Open | 11 | blue | strategist |
| 1194 | ablation | Autonomous | Rush | 1038 | Open | 12 | red | strategist |
| 1195 | ablation | Autonomous | Rush | 1038 | Open | 12 | blue | strategist |
| 1196 | ablation | Autonomous | Rush | 1039 | Open | 13 | red | strategist |
| 1197 | ablation | Autonomous | Rush | 1039 | Open | 13 | blue | strategist |
| 1198 | ablation | Autonomous | Rush | 1040 | Open | 14 | red | strategist |
| 1199 | ablation | Autonomous | Rush | 1040 | Open | 14 | blue | opponent |
| 1200 | ablation | Autonomous | Economy | 1001 | Caves | 13 | red | opponent |
| 1201 | ablation | Autonomous | Economy | 1001 | Caves | 13 | blue | strategist |
| 1202 | ablation | Autonomous | Economy | 1002 | Caves | 14 | red | strategist |
| 1203 | ablation | Autonomous | Economy | 1002 | Caves | 14 | blue | opponent |
| 1204 | ablation | Autonomous | Economy | 1003 | Caves | 15 | red | strategist |
| 1205 | ablation | Autonomous | Economy | 1003 | Caves | 15 | blue | opponent |
| 1206 | ablation | Autonomous | Economy | 1004 | Caves | 16 | red | opponent |
| 1207 | ablation | Autonomous | Economy | 1004 | Caves | 16 | blue | opponent |
| 1208 | ablation | Autonomous | Economy | 1005 | Highlands | 7 | red | strategist |
| 1209 | ablation | Autonomous | Economy | 1005 | Highlands | 7 | blue | opponent |
| 1210 | ablation | Autonomous | Economy | 1006 | Highlands | 8 | red | opponent |
| 1211 | ablation | Autonomous | Economy | 1006 | Highlands | 8 | blue | opponent |
| 1212 | ablation | Autonomous | Economy | 1007 | Highlands | 9 | red | opponent |
| 1213 | ablation | Autonomous | Economy | 1007 | Highlands | 9 | blue | opponent |
| 1214 | ablation | Autonomous | Economy | 1008 | Highlands | 10 | red | opponent |
| 1215 | ablation | Autonomous | Economy | 1008 | Highlands | 10 | blue | strategist |
| 1216 | ablation | Autonomous | Economy | 1009 | Highlands | 11 | red | opponent |
| 1217 | ablation | Autonomous | Economy | 1009 | Highlands | 11 | blue | strategist |
| 1218 | ablation | Autonomous | Economy | 1010 | Highlands | 12 | red | opponent |
| 1219 | ablation | Autonomous | Economy | 1010 | Highlands | 12 | blue | strategist |
| 1220 | ablation | Autonomous | Economy | 1011 | Highlands | 13 | red | strategist |
| 1221 | ablation | Autonomous | Economy | 1011 | Highlands | 13 | blue | strategist |
| 1222 | ablation | Autonomous | Economy | 1012 | Highlands | 14 | red | opponent |
| 1223 | ablation | Autonomous | Economy | 1012 | Highlands | 14 | blue | opponent |
| 1224 | ablation | Autonomous | Economy | 1013 | Highlands | 15 | red | opponent |
| 1225 | ablation | Autonomous | Economy | 1013 | Highlands | 15 | blue | strategist |
| 1226 | ablation | Autonomous | Economy | 1014 | Highlands | 16 | red | strategist |
| 1227 | ablation | Autonomous | Economy | 1014 | Highlands | 16 | blue | strategist |
| 1228 | ablation | Autonomous | Economy | 1015 | Contested | 7 | red | strategist |
| 1229 | ablation | Autonomous | Economy | 1015 | Contested | 7 | blue | opponent |
| 1230 | ablation | Autonomous | Economy | 1016 | Contested | 8 | red | strategist |
| 1231 | ablation | Autonomous | Economy | 1016 | Contested | 8 | blue | opponent |
| 1232 | ablation | Autonomous | Economy | 1017 | Contested | 9 | red | strategist |
| 1233 | ablation | Autonomous | Economy | 1017 | Contested | 9 | blue | opponent |
| 1234 | ablation | Autonomous | Economy | 1018 | Contested | 10 | red | strategist |
| 1235 | ablation | Autonomous | Economy | 1018 | Contested | 10 | blue | opponent |
| 1236 | ablation | Autonomous | Economy | 1019 | Contested | 11 | red | strategist |
| 1237 | ablation | Autonomous | Economy | 1019 | Contested | 11 | blue | strategist |
| 1238 | ablation | Autonomous | Economy | 1020 | Contested | 12 | red | strategist |
| 1239 | ablation | Autonomous | Economy | 1020 | Contested | 12 | blue | strategist |
| 1240 | ablation | Autonomous | Economy | 1021 | Contested | 13 | red | strategist |
| 1241 | ablation | Autonomous | Economy | 1021 | Contested | 13 | blue | strategist |
| 1242 | ablation | Autonomous | Economy | 1022 | Contested | 14 | red | strategist |
| 1243 | ablation | Autonomous | Economy | 1022 | Contested | 14 | blue | opponent |
| 1244 | ablation | Autonomous | Economy | 1023 | Contested | 15 | red | opponent |
| 1245 | ablation | Autonomous | Economy | 1023 | Contested | 15 | blue | strategist |
| 1246 | ablation | Autonomous | Economy | 1024 | Contested | 16 | red | opponent |
| 1247 | ablation | Autonomous | Economy | 1024 | Contested | 16 | blue | opponent |
| 1248 | ablation | Autonomous | Economy | 1025 | Open | 7 | red | opponent |
| 1249 | ablation | Autonomous | Economy | 1025 | Open | 7 | blue | strategist |
| 1250 | ablation | Autonomous | Economy | 1026 | Open | 8 | red | strategist |
| 1251 | ablation | Autonomous | Economy | 1026 | Open | 8 | blue | opponent |
| 1252 | ablation | Autonomous | Economy | 1027 | Open | 9 | red | strategist |
| 1253 | ablation | Autonomous | Economy | 1027 | Open | 9 | blue | opponent |
| 1254 | ablation | Autonomous | Economy | 1028 | Open | 10 | red | opponent |
| 1255 | ablation | Autonomous | Economy | 1028 | Open | 10 | blue | opponent |
| 1256 | ablation | Autonomous | Economy | 1029 | Open | 11 | red | opponent |
| 1257 | ablation | Autonomous | Economy | 1029 | Open | 11 | blue | opponent |
| 1258 | ablation | Autonomous | Economy | 1030 | Open | 12 | red | opponent |
| 1259 | ablation | Autonomous | Economy | 1030 | Open | 12 | blue | opponent |
| 1260 | ablation | Autonomous | Economy | 1031 | Open | 13 | red | strategist |
| 1261 | ablation | Autonomous | Economy | 1031 | Open | 13 | blue | opponent |
| 1262 | ablation | Autonomous | Economy | 1032 | Open | 14 | red | opponent |
| 1263 | ablation | Autonomous | Economy | 1032 | Open | 14 | blue | opponent |
| 1264 | ablation | Autonomous | Economy | 1033 | Open | 15 | red | strategist |
| 1265 | ablation | Autonomous | Economy | 1033 | Open | 15 | blue | opponent |
| 1266 | ablation | Autonomous | Economy | 1034 | Open | 16 | red | opponent |
| 1267 | ablation | Autonomous | Economy | 1034 | Open | 16 | blue | strategist |
| 1268 | ablation | Autonomous | Economy | 1035 | Caves | 7 | red | strategist |
| 1269 | ablation | Autonomous | Economy | 1035 | Caves | 7 | blue | opponent |
| 1270 | ablation | Autonomous | Economy | 1036 | Caves | 8 | red | opponent |
| 1271 | ablation | Autonomous | Economy | 1036 | Caves | 8 | blue | strategist |
| 1272 | ablation | Autonomous | Economy | 1037 | Caves | 9 | red | opponent |
| 1273 | ablation | Autonomous | Economy | 1037 | Caves | 9 | blue | opponent |
| 1274 | ablation | Autonomous | Economy | 1038 | Caves | 10 | red | opponent |
| 1275 | ablation | Autonomous | Economy | 1038 | Caves | 10 | blue | opponent |
| 1276 | ablation | Autonomous | Economy | 1039 | Caves | 11 | red | opponent |
| 1277 | ablation | Autonomous | Economy | 1039 | Caves | 11 | blue | opponent |
| 1278 | ablation | Autonomous | Economy | 1040 | Caves | 12 | red | strategist |
| 1279 | ablation | Autonomous | Economy | 1040 | Caves | 12 | blue | opponent |
| 1280 | sanity | Full | Commander | 2001 | Open | 7 | red | opponent |
| 1281 | sanity | Full | Commander | 2001 | Open | 7 | blue | strategist |
| 1282 | sanity | Full | Commander | 2002 | Open | 8 | red | opponent |
| 1283 | sanity | Full | Commander | 2002 | Open | 8 | blue | strategist |
| 1284 | sanity | Full | Commander | 2003 | Open | 9 | red | opponent |
| 1285 | sanity | Full | Commander | 2003 | Open | 9 | blue | strategist |
| 1286 | sanity | Full | Commander | 2004 | Open | 10 | red | strategist |
| 1287 | sanity | Full | Commander | 2004 | Open | 10 | blue | opponent |
| 1288 | sanity | Full | Commander | 2005 | Open | 11 | red | strategist |
| 1289 | sanity | Full | Commander | 2005 | Open | 11 | blue | opponent |
| 1290 | sanity | Full | Commander | 2006 | Open | 12 | red | strategist |
| 1291 | sanity | Full | Commander | 2006 | Open | 12 | blue | opponent |
| 1292 | sanity | Full | Commander | 2007 | Open | 13 | red | opponent |
| 1293 | sanity | Full | Commander | 2007 | Open | 13 | blue | strategist |
| 1294 | sanity | Full | Commander | 2008 | Open | 14 | red | opponent |
| 1295 | sanity | Full | Commander | 2008 | Open | 14 | blue | strategist |
| 1296 | sanity | Full | Commander | 2009 | Open | 15 | red | opponent |
| 1297 | sanity | Full | Commander | 2009 | Open | 15 | blue | strategist |
| 1298 | sanity | Full | Commander | 2010 | Open | 16 | red | opponent |
| 1299 | sanity | Full | Commander | 2010 | Open | 16 | blue | strategist |
| 1300 | sanity | Full | Commander | 2011 | Caves | 7 | red | strategist |
| 1301 | sanity | Full | Commander | 2011 | Caves | 7 | blue | opponent |
| 1302 | sanity | Full | Commander | 2012 | Caves | 8 | red | opponent |
| 1303 | sanity | Full | Commander | 2012 | Caves | 8 | blue | strategist |
| 1304 | sanity | Full | Commander | 2013 | Caves | 9 | red | opponent |
| 1305 | sanity | Full | Commander | 2013 | Caves | 9 | blue | strategist |
| 1306 | sanity | Full | Commander | 2014 | Caves | 10 | red | strategist |
| 1307 | sanity | Full | Commander | 2014 | Caves | 10 | blue | opponent |
| 1308 | sanity | Full | Commander | 2015 | Caves | 11 | red | opponent |
| 1309 | sanity | Full | Commander | 2015 | Caves | 11 | blue | strategist |
| 1310 | sanity | Full | Commander | 2016 | Caves | 12 | red | strategist |
| 1311 | sanity | Full | Commander | 2016 | Caves | 12 | blue | opponent |
| 1312 | sanity | Full | Commander | 2017 | Caves | 13 | red | opponent |
| 1313 | sanity | Full | Commander | 2017 | Caves | 13 | blue | strategist |
| 1314 | sanity | Full | Commander | 2018 | Caves | 14 | red | opponent |
| 1315 | sanity | Full | Commander | 2018 | Caves | 14 | blue | strategist |
| 1316 | sanity | Full | Commander | 2019 | Caves | 15 | red | opponent |
| 1317 | sanity | Full | Commander | 2019 | Caves | 15 | blue | strategist |
| 1318 | sanity | Full | Commander | 2020 | Caves | 16 | red | strategist |
| 1319 | sanity | Full | Commander | 2020 | Caves | 16 | blue | opponent |
| 1320 | sanity | Full | Commander | 2021 | Highlands | 7 | red | strategist |
| 1321 | sanity | Full | Commander | 2021 | Highlands | 7 | blue | opponent |
| 1322 | sanity | Full | Commander | 2022 | Highlands | 8 | red | opponent |
| 1323 | sanity | Full | Commander | 2022 | Highlands | 8 | blue | strategist |
| 1324 | sanity | Full | Commander | 2023 | Highlands | 9 | red | strategist |
| 1325 | sanity | Full | Commander | 2023 | Highlands | 9 | blue | opponent |
| 1326 | sanity | Full | Commander | 2024 | Highlands | 10 | red | opponent |
| 1327 | sanity | Full | Commander | 2024 | Highlands | 10 | blue | strategist |
| 1328 | sanity | Full | Commander | 2025 | Highlands | 11 | red | opponent |
| 1329 | sanity | Full | Commander | 2025 | Highlands | 11 | blue | strategist |
| 1330 | sanity | Full | Commander | 2026 | Highlands | 12 | red | strategist |
| 1331 | sanity | Full | Commander | 2026 | Highlands | 12 | blue | opponent |
| 1332 | sanity | Full | Commander | 2027 | Highlands | 13 | red | opponent |
| 1333 | sanity | Full | Commander | 2027 | Highlands | 13 | blue | strategist |
| 1334 | sanity | Full | Commander | 2028 | Highlands | 14 | red | strategist |
| 1335 | sanity | Full | Commander | 2028 | Highlands | 14 | blue | opponent |
| 1336 | sanity | Full | Commander | 2029 | Highlands | 15 | red | opponent |
| 1337 | sanity | Full | Commander | 2029 | Highlands | 15 | blue | strategist |
| 1338 | sanity | Full | Commander | 2030 | Highlands | 16 | red | strategist |
| 1339 | sanity | Full | Commander | 2030 | Highlands | 16 | blue | opponent |
| 1340 | sanity | Full | Commander | 2031 | Contested | 7 | red | strategist |
| 1341 | sanity | Full | Commander | 2031 | Contested | 7 | blue | opponent |
| 1342 | sanity | Full | Commander | 2032 | Contested | 8 | red | opponent |
| 1343 | sanity | Full | Commander | 2032 | Contested | 8 | blue | strategist |
| 1344 | sanity | Full | Commander | 2033 | Contested | 9 | red | strategist |
| 1345 | sanity | Full | Commander | 2033 | Contested | 9 | blue | opponent |
| 1346 | sanity | Full | Commander | 2034 | Contested | 10 | red | opponent |
| 1347 | sanity | Full | Commander | 2034 | Contested | 10 | blue | strategist |
| 1348 | sanity | Full | Commander | 2035 | Contested | 11 | red | strategist |
| 1349 | sanity | Full | Commander | 2035 | Contested | 11 | blue | opponent |
| 1350 | sanity | Full | Commander | 2036 | Contested | 12 | red | strategist |
| 1351 | sanity | Full | Commander | 2036 | Contested | 12 | blue | opponent |
| 1352 | sanity | Full | Commander | 2037 | Contested | 13 | red | opponent |
| 1353 | sanity | Full | Commander | 2037 | Contested | 13 | blue | strategist |
| 1354 | sanity | Full | Commander | 2038 | Contested | 14 | red | strategist |
| 1355 | sanity | Full | Commander | 2038 | Contested | 14 | blue | opponent |
| 1356 | sanity | Full | Commander | 2039 | Contested | 15 | red | strategist |
| 1357 | sanity | Full | Commander | 2039 | Contested | 15 | blue | opponent |
| 1358 | sanity | Full | Commander | 2040 | Contested | 16 | red | opponent |
| 1359 | sanity | Full | Commander | 2040 | Contested | 16 | blue | strategist |
