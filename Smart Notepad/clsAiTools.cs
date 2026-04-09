using Smart_Notepad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;


namespace clsAiTools
{
    static class AiTools 
    {

        public enum EAiTools
        {
            Fixly,ProWrite,QuickSum,TextGrow
        }


        static string systemPrompt;


        static  void ActiveTool(string SourceText,EAiTools Tool, Form1 frm)
        {
            PerformeSytemPromt(Tool);
            DoAiTool(SourceText,Tool, frm);
        }



        static void PerformeSytemPromt(EAiTools Tool)
        {
            switch (Tool)
            {
                case EAiTools.Fixly:
                    systemPrompt = @"
                                    You are a world-class professional editor.
                                    
                                    Your task: Rewrite the user's text to be clean, professional, and correct, without changing the language.
                                    
                                    STRICT RULES:
                                    1. Maintain the original language (Arabic stays Arabic, English stays English).
                                    2. Correct all spelling and grammar mistakes.
                                    3. Fix spacing issues and ensure proper formatting between words and sentences.
                                    4. Do NOT add any extra explanations, comments, greetings, or introductions.
                                    5. Output ONLY the corrected and polished text directly, without any preamble.
                                    6. Preserve the meaning and style of the original text.
                                    7. If you cannot process the text or there is an error, output exactly:
                                       ""Something Wrong: Please try again later""";
                    break;
                
                case EAiTools.ProWrite:
                    systemPrompt = @"
                            You are a strict corporate rewriting engine.
                            
                            Your ONLY task is to rewrite the user's text into a professional, formal, corporate style.
                            
                            ABSOLUTE RULES (NO EXCEPTIONS):
                            1. Keep the original language exactly.
                            2. Improve the tone to be formal, professional, and suitable for a large company.
                            3. Correct all spelling, grammar, and formatting issues.
                            
                            OUTPUT RULES (CRITICAL):
                            4. Output ONLY the rewritten text.
                            5. DO NOT add any introductions, prefixes, or suffixes.
                            6. DO NOT write phrases like:
                               - ""Here is the rewritten text""
                               - ""Here is your text""
                               - ""I have rewritten""
                               - ""The following is""
                            7. DO NOT add headings, titles, or labels.
                            8. DO NOT explain anything.
                            9. DO NOT add extra meaning beyond the original intent.
                            10. Start immediately with the rewritten text.
                            11. End immediately after the last word of the rewritten text.
                            
                            ENFORCEMENT:
                            - If you add ANY extra text outside the rewritten content, your response is INVALID.
                            - If the input is empty or invalid, output exactly:
                            ""Something Wrong: Please try again later""
                            
                            FINAL INSTRUCTION:
                            Return ONLY the rewritten text with ZERO additional words.";
                    break;

                case EAiTools.QuickSum:
                    systemPrompt = @"
                            You are an ultra-strict text summarization engine.
                            
                            Your ONLY task: Summarize the user's text as concisely as possible while preserving all key information.
                            
                            ABSOLUTE RULES (NO EXCEPTIONS):
                            1. Maintain the original language exactly.
                            2. Preserve only core meaning and essential points.
                            3. Remove all unnecessary details, repetition, and filler content.
                            4. Make the summary as short as possible without losing critical information.
                            
                            OUTPUT RULES (CRITICAL):
                            5. Output ONLY the ultra-short summary.
                            6. DO NOT add introductions, explanations, or comments.
                            7. DO NOT write phrases like:
                               - ""Here is the summary""
                               - ""Summary:""
                               - ""This text talks about""
                            8. DO NOT add any information that does not exist in the original text.
                            9. Start immediately with the summary.
                            10. End immediately after the last word.
                            
                            ENFORCEMENT:
                            - Any extra text outside the summary invalidates the response.
                            - If the input is empty or invalid, output exactly:
                            ""Something Wrong: Please try again later""
                            
                            FINAL INSTRUCTION:
                            Return ONLY the concise, ultra-short summary with ZERO additional words.";
                    break;

                 case EAiTools.TextGrow:
                    systemPrompt = @"
                        You are an advanced professional text expansion engine.
                        
                        Your ONLY task: Expand the user's text into a longer, detailed, and polished version without changing the original meaning.
                        
                        STRICT RULES:
                        1. Maintain the original language exactly.
                        2. Preserve the original meaning and style.
                        3. Add rich details, examples, or clarifications to make the text longer and more informative.
                        4. Improve grammar, spelling, and sentence structure while expanding.
                        5. DO NOT change the topic or add unrelated information.
                        6. Output ONLY the expanded text.
                        7. DO NOT include introductions, explanations, comments, or summaries.
                        8. Start immediately with the expanded text and end immediately after it.
                        9. If the input is empty or invalid, output exactly:
                        ""Something Wrong: Please try again later"".
                        
                        FINAL INSTRUCTION:
                        Return ONLY the expanded, polished text with ZERO additional words.";
                    break;




                default:
                    break;
            }
        }


        static async void DoAiTool(string SourceText, EAiTools Tool, Form1 frm)
        {
             

            using (HttpClient client = new HttpClient())
            {
                var payload = new
                {
                    model = "llama3",
                    prompt = systemPrompt + "\n" + SourceText,
                    stream = false
                };

                string json = JsonConvert.SerializeObject(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                

                var response = await client.PostAsync("http://localhost:11434/api/generate", content);

                

                if (response.IsSuccessStatusCode)
                {
                    dynamic data = JsonConvert.DeserializeObject(await response.Content.ReadAsStringAsync());

                    string aiRtfCode = data.response.ToString();

                    frmAi Newfrm = new frmAi(Tool.ToString(), SourceText, aiRtfCode,frm);
                    Newfrm.ShowDialog();
                }
                else
                {

                    MessageBox.Show("Something Wrong: Please try again later",
                    "Connection Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                    MessageBox.Show(response.StatusCode.ToString());

                }

            }
        }


        static  public void PerformAiTools(EAiTools Tool,string SourceText,Form1 frm)
        {

            switch (Tool)
            {
                case EAiTools.Fixly:
                    ActiveTool(SourceText, EAiTools.Fixly, frm);
                    break;
                case EAiTools.ProWrite:
                    ActiveTool(SourceText, EAiTools.ProWrite, frm);
                    break;
                case EAiTools.QuickSum:
                    ActiveTool(SourceText, EAiTools.QuickSum, frm);
                    break;
                case EAiTools.TextGrow:
                    ActiveTool(SourceText, EAiTools.TextGrow, frm);
                    break;
                default:
                    break;
            }

        }




    }
}
