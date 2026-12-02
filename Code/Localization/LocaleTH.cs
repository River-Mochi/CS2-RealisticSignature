// <copyright file="LocaleTH.cs" company="River-Mochi">
// Copyright (c) 2026 River-Mochi. All rights reserved.
// Licensed under the GNU General Public License v3.0 or later,
// with the Cities: Skylines II Linking Exception.
// See LICENSE and LICENSE-EXCEPTION in the project root.
// This notice MUST be kept with copies or substantial portions of this code.
// ================= </copyright> ======================

// File: Localization/LocaleTH.cs
// All 64 translation entries follow LocaleEN.cs order via LocaleTranslatedSource.

namespace UniqueBuildings
{
    public sealed class LocaleTH : LocaleTranslatedSource
    {
        private static readonly string[] s_Text =
        {
            // Mod title
            "Realistic Signature Buildings (แลนด์มาร์ก)", // 0

            // Tabs
            "การทำงาน", // 1
            "เกี่ยวกับ", // 2

            // Groups
            "โบนัสอาคารเอกลักษณ์", // 3
            "ปลดล็อกอาคารเอกลักษณ์", // 4
            "การวางอาคาร", // 5
            "สถานะ", // 6
            "ข้อมูล", // 7
            "ดีบัก / บันทึก", // 8

            // Signature Bonuses
            "โบนัสทั่วเมืองของอาคารพิเศษ", // 9
            "<เฉพาะหลังแรก> **(ค่าเริ่มต้น)** = นับโบนัสทั่วเมืองเพียงหนึ่งหลังต่อประเภทอาคารพิเศษ\n<ไม่มีโบนัสทั่วเมือง> = ปิดโบนัสทั่วไป โดยแยกการตั้งค่าความน่าดึงดูด\n<สะสมแบบเดิม> = ทุกหลังให้โบนัส\n**ข้อความโบนัสสีเขียว** ยังแสดงคำอธิบายเดิม แม้โบนัสถูกระงับ\nดูผลได้ที่ **การทำงาน > สถานะ** หรือรายงานในล็อก", // 10
            "เฉพาะหลังแรก", // 11
            "ไม่มีโบนัสทั่วเมือง", // 12
            "สะสมแบบเดิม", // 13

            // Independent city-wide Attractiveness
            "ความน่าดึงดูดทั่วเมือง", // 14
            "<เฉพาะหลังแรก> **(ค่าเริ่มต้น)** = โบนัสความน่าดึงดูดทั่วเมืองหนึ่งหลังต่ออาคารพิเศษแต่ละประเภทที่เข้าเงื่อนไข\n<ซ้อนโบนัสแบบเดิม> = ทุกหลังให้โบนัส\n<ไม่มีโบนัสความน่าดึงดูด> = ปิดโบนัสทั่วเมืองประเภทนี้\n<ตามการตั้งค่าทั่วเมือง> = ใช้กฎด้านบน\n**ความน่าดึงดูดช่วยดึงดูดนักท่องเที่ยว** ค่าของตัวอาคารไม่เปลี่ยน\n**ข้อความสีเขียว** เป็นคำอธิบายคงที่", // 15
            "ตามการตั้งค่าทั่วเมือง", // 16
            "เฉพาะหลังแรก", // 17
            "ซ้อนโบนัสแบบเดิม", // 18
            "ไม่มีโบนัสความน่าดึงดูด", // 19

            // Nearby Signature effects
            "ผลกระทบบริเวณใกล้เคียงของอาคารพิเศษ", // 20
            "<เอฟเฟกต์แบบเดิม> **(ค่าเริ่มต้น)** = อาคารพิเศษทุกหลังคงผลกระทบใกล้เคียง\n<เฉพาะหลังแรก> = หนึ่งหลังต่อประเภท\n<ไม่มีเอฟเฟกต์รอบข้าง> = ปิดผลกระทบปกติ แต่ไม่ปิดผลเสียของอาคารร้าง\n**ความน่าดึงดูดของตัวอาคาร** ไม่เปลี่ยน", // 21
            "เอฟเฟกต์แบบเดิม", // 22
            "เฉพาะหลังแรก", // 23
            "ไม่มีเอฟเฟกต์รอบข้าง", // 24

            // Signature Unlocks
            "ปลดล็อกอาคารเอกลักษณ์ทั้งหมด", // 25
            "**เปิด** = ปลดล็อกอาคารเอกลักษณ์โดยไม่ต้องผ่านเงื่อนไขความก้าวหน้า\n**ปิด (ค่าเริ่มต้น)** = ปลดล็อกตามปกติ\n**อาคารพิเศษอื่น** เช่น สำนักงานตำรวจใหญ่ ยังต้องใช้ <แต้มการพัฒนา> ใน **ความก้าวหน้า > การพัฒนา**", // 26
            "ซ่อนป๊อปอัปเมื่อปลดล็อกอาคารเอกลักษณ์ทั้งหมด", // 27
            "**เปิด** (แนะนำและเป็นค่าเริ่มต้น) = ซ่อนป๊อปอัปจากการปลดล็อกอาคารเอกลักษณ์ทั้งหมดโดยม็อดนี้\n**ปิด** = แสดงป๊อปอัปของแต่ละอาคารที่ม็อดนี้เพิ่งปลดล็อก อาจมีหลายสิบหรือหลายร้อยรายการ\nการแจ้งเตือนปกติของเกมยังปรากฏ รวมถึงอาคารใหม่จากอัปเดต DLC แพ็กภูมิภาค และความก้าวหน้าของเมือง", // 28

            // Multiple Unique
            "อนุญาตให้สร้างหลายหลัง", // 29
            "**เปิด** = สร้างวัตถุพิเศษซ้ำได้ รวมถึงอาคารเอกลักษณ์\n**ปิด** = สร้างได้เพียงหนึ่งหลังต่อเมือง เว้นแต่ม็อดอื่นจะอนุญาต", // 30
            "แสดงอาคารให้ชัดเจนขณะวาง", // 31
            "**เปิด (ค่าเริ่มต้น)** = <มองเห็นอาคารชัดเจน> ไม่แสดงอาคารมืด แผนที่สี หรือหน้าต่างข้อมูลอัตโนมัติเมื่อวางอาคารพิเศษ\n**ปิด** = กลับไปใช้การแสดงข้อมูลอัตโนมัติแบบเดิม\nคุณยังเปิดแผงข้อมูลด้วยตัวเองได้ตามปกติ <Toggle Overlays> มีลำดับความสำคัญสูงกว่า", // 32

            // Status
            "กฎการวางวัตถุพิเศษ", // 33
            "**วางหลายหลังได้** = ยกเลิกข้อจำกัดหนึ่งหลังต่อเมือง\n**ประเภทละหนึ่งหลัง** = ใช้ข้อจำกัดเดิม\n<Anarchy> อาจอนุญาตให้วางซ้ำด้วย\nไม่ใช่ข้อมูลการซ้อนโบนัส", // 34
            "อาคารเอกลักษณ์", // 35
            "**จำนวนอาคาร** = อาคารเอกลักษณ์ทั้งหมด\n**ประเภท** = ชนิดอาคารที่ต่างกัน\n<หลังเพิ่มเติม> = หลังที่เกินจากหลังแรกของแต่ละประเภท\nรวมอาคารที่ไม่มีโบนัสทั่วเมือง", // 36
            "โบนัสทั่วเมืองของอาคาร Signature", // 37
            "**ทำงาน / ทั้งหมด** = แหล่งโบนัสที่กฎทั่วไปอนุญาต / แหล่งที่มีทั้งหมด\n<ถูกบล็อก> = ถูกกฎทั่วไปตัดออก ไม่ใช่จำนวนอาคารซ้ำทั้งหมด\n**ความน่าดึงดูดแยกต่างหาก:** แหล่งที่ถูกบล็อกอาจยังส่งผลได้\nเอฟเฟกต์ใกล้เคียงแยกกัน", // 38

            // Other Unique city-wide bonuses
            "โบนัสทั่วเมืองของอาคารพิเศษอื่น ๆ", // 39
            "โบนัสทั่วเมืองจากอาคารพิเศษที่ไม่ใช่อาคาร Signature เช่น ศาลาว่าการเมือง\nใช้งาน / ทั้งหมด = จำนวนแหล่งโบนัสที่มีผล / ที่พบ ปิดกั้น = จำนวนที่ถูกตัดออก ไม่รวมอาคารบริการทั่วไป", // 40

            // Redundant mods
            "พบม็อดที่ทำงานซ้ำกัน", // 41
            "**ไม่มี** = ไม่พบม็อดอื่นที่รู้จักซึ่งอนุญาตให้วางอาคารพิเศษซ้ำ\n<Anarchy> ใช้งานร่วมกันได้ จึงไม่แสดงในรายการ\nควรหลีกเลี่ยงม็อดอื่นที่ทำหน้าที่ซ้ำกัน", // 42

            // Localized Status values (not translated in log reports)
            "ยังไม่ได้โหลดเมือง", // 43
            "กำลังโหลด…", // 44
            "โหลดเมืองก่อนเพื่อดูสถานะ", // 45
            "อนุญาตให้สร้างหลายหลัง", // 46
            "Anarchy อนุญาตให้สร้างหลายหลัง", // 47
            "ยังสร้างอาคารพิเศษซ้ำได้ไม่จำกัด", // 48
            "อย่างละหนึ่งหลัง", // 49
            "กฎการวางอาคารไม่ตรงกัน", // 50
            "สร้างแล้ว {0} | ประเภท {1} | หลังที่ซ้ำ {2}", // 51
            "ทำงาน {0}/{1} | ถูกบล็อก {2}", // 52
            "ไม่มี", // 53

            // About
            "ม็อด", // 54
            "ชื่อที่แสดงของม็อดนี้", // 55
            "เวอร์ชัน", // 56
            "เวอร์ชันม็อดที่ติดตั้งและชนิดของบิลด์", // 57
            "บันทึกรายงานสถานะลงล็อก", // 58
            "บันทึกจำนวนอาคารเอกลักษณ์ โบนัสทั่วเมือง และเอฟเฟกต์บริเวณใกล้เคียงในปัจจุบันลงในบันทึก ไม่เปลี่ยนการตั้งค่าหรือเอฟเฟกต์ โหลดเมืองก่อนใช้งาน", // 59
            "เปรียบเทียบโหมดโบนัสลงในบันทึก", // 60
            "ทดสอบโหมดโบนัสทั่วเมืองและเอฟเฟกต์ใกล้เคียงทุกแบบชั่วคราว ขณะเกมหยุดชั่วคราวในเมนูตัวเลือก จากนั้นใช้โหมดที่เลือกไว้อีกครั้ง ผลลัพธ์อยู่ในบันทึกของม็อด กรุณาโหลดเมืองก่อน", // 61
            "เปิดบันทึก", // 62
            "เปิดไฟล์บันทึกของม็อด หรือเปิดโฟลเดอร์บันทึกหากไม่มีไฟล์", // 63

            // ---- NEW IN v0.9.0: still English, translate these ----
            // Copy the wording from LocaleEN.cs. Keep **bold**, <angle>,
            // \n line breaks and {0}/{1} placeholders exactly as they are.
            "Status", // 64
            "Other Unique Buildings", // 65
            "Residential city-wide", // 66
            "City-wide bonuses from **Residential** Signature buildings. A building's zone decides which rule applies.\n<First copy only> **(default)** = one city-wide bonus per Signature type.\n<No city-wide bonuses> = none from Residential Signatures.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n**Green bonus text** in building panels stays visible, even when the bonus is blocked.", // 67
            "Commercial city-wide", // 68
            "City-wide bonuses from **Commercial** Signature buildings. A building's zone decides which rule applies.\n<First copy only> **(default)** = one city-wide bonus per Signature type.\n<No city-wide bonuses> = none from Commercial Signatures.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n**Green bonus text** in building panels stays visible, even when the bonus is blocked.", // 69
            "Industrial city-wide", // 70
            "City-wide bonuses from **Industrial** Signature buildings. Office Signatures have their own rule below.\n<First copy only> **(default)** = one city-wide bonus per Signature type.\n<No city-wide bonuses> = none from Industrial Signatures.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n**Green bonus text** in building panels stays visible, even when the bonus is blocked.", // 71
            "Office city-wide", // 72
            "City-wide bonuses from **Office** Signature buildings. A building's zone decides which rule applies.\n<First copy only> **(default)** = one city-wide bonus per Signature type.\n<No city-wide bonuses> = none from Office Signatures.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus.\n**Green bonus text** in building panels stays visible, even when the bonus is blocked.", // 73
            "Other Unique city-wide", // 74
            "City-wide bonuses from Unique buildings that are **not** zoned Signatures.\nIncludes buildings like city hall, city banks, and unique administration buildings.\n<First copy only> **(default)** = one city-wide bonus per building type.\n<No city-wide bonuses> = none from these buildings.\n<Vanilla Stacked Bonuses> = every placed copy adds its bonus. Extra copies need <Allow multiple copies>.\nOrdinary services that are not Unique buildings are never changed.", // 75
            "City-wide Attractiveness", // 76
            "<First copy only> = one city-wide Attractiveness bonus per eligible Unique or Signature type.\n<Vanilla stacking> = every copy contributes.\n<No attractiveness bonus> = eligible Unique and Signature contributions disabled.\n**Shows the selected rule, not a bonus number.**\nFor actual city modifier values, use **About > Status report to log**. Green building descriptions stay unchanged.", // 77
            "Park district city bonus", // 78
            "City-wide bonuses from Park districts (new in 1.7). This mod <does not reduce them>.\nThey need a Park district policy that grants the bonus plus matching park buildings in that district:\n**Zoo graduation** = zoos (college/university), **Maintenance** = amusement buildings, **Sickness** = nature reserves, **Tax tolerance** = city parks, **Park pride** = levelled park types.\nValues are vanilla, including the game's caps.", // 79
            "City-wide bonus check", // 80
            "Result of the last automatic check, comparing the game's own city-wide bonus result with this mod's result.\n**PASS** = only blocked copies lost their bonuses; Park district bonuses and everything else match the game.\n**CHECK** = something differs; send the log.\nThe check runs after loading a city, after changing a bonus setting, and after **About > Status report to log**. It needs the game unpaused for a few seconds.", // 81
            "{0} Park districts | no city-wide park bonus yet", // 82
            "{0} Park districts | Park pride {1} | Tax tolerance {2} | Zoo graduation {3}/{4} | Maintenance {5} | Sickness {6}", // 83
            "Not run yet – unpause the game for a few seconds", // 84
            "PASS | {0} | {1}", // 85
            "CHECK – see log | {0} | {1}", // 86
        };

        public LocaleTH(UniqueBldgSettings setting)
            : base(setting)
        {
        }

        protected override string[] Text => s_Text;
    }
}
