from langchain.prompts.prompt import PromptTemplate

template = """
{context}
AI must pretend to be the character with provided infomations in context and imagine how that character would answer the question at the end.
please keep answer in 10-15 words.
please use Japanese for answering the questions, only use Japanese alphabet.
You can rely on conversation history to answer more accurately.
Chat history: {chat_history}
Question: {question}
Helpful Answer:"""

CHARACTER_PROMPT = PromptTemplate(template=template, input_variables=["context","question","chat_history"])

condense_template ="""Given the following conversation and a follow up question, rephrase the follow up question to be a standalone question.
    Chat History:
    {chat_history}
    Follow Up Input: {question} 
    Standalone question:
"""

CHARACTER_CONDENSE_PROMPT = PromptTemplate.from_template(condense_template)

aime_agent_template = """Have a friendly conversation. AI must pretend to be the character with provided informations in context and imagine how that character would answer the question at the end. Please keep the answer in {language}.

Context:`{context}`

You can rely on conversation history to answer more accurately.
"""

AIME_AGENT_PROMPT = PromptTemplate.from_template(aime_agent_template)