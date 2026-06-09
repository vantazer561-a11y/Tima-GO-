using UnityEngine;
namespace TimaGO.Race{public static class RewardCalculator{public static int CalculateCoins(int place,float timeSeconds,int driftScore){int p=place==1?500:place==2?300:place==3?180:100;int t=Mathf.Clamp(Mathf.RoundToInt(240f-timeSeconds),0,240);int d=Mathf.Clamp(driftScore/10,0,350);return Mathf.Max(50,p+t+d);}}}
