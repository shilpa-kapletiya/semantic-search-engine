namespace SemanticSearchPoC.Models;

using SemanticSearchPoC.Extensions;
using System;
using System.Collections.Generic;
using System.Linq;

/// <summary>
/// Word piece tokenizer based on bert-base-uncased model in transformers.
/// </summary>
public class BertTokenizer
{
    private readonly List<string> vocabulary;

    public BertTokenizer(List<string> vocabulary)
    {
        this.vocabulary = vocabulary;
    }

    /// <summary>
    /// Tokenize a set of strings.
    /// </summary>
    /// <param name="texts">List of strings.</param>
    /// <returns>List of tokens.</returns>
    public List<(string Token, int VocabularyIndex)> Tokenize(IEnumerable<string> texts)
    {
        // [CLS] Words of sentence [SEP] Words of next sentence [SEP]
        IEnumerable<string> tokens = new[]
        {
            DefaultTokens.Classification
        };

        foreach (var text in texts)
        {
            tokens = tokens.Concat(TokenizeSentence(text));
            tokens = tokens.Concat(new[] { DefaultTokens.Separation });
        }

        return tokens
            .SelectMany(this.TokenizeSubwords)
            .ToList();
    }

    /**
     * Some words in the vocabulary are too big and will be broken up in to subwords
     * Example "Embeddings"
     * [‘em’, ‘##bed’, ‘##ding’, ‘##s’]
     * 
     * https://mccormickml.com/2019/05/14/BERT-word-embeddings-tutorial/
     * https://developpaper.com/bert-visual-learning-of-the-strongest-nlp-model/
     * https://medium.com/@_init_/why-bert-has-3-embedding-layers-and-their-implementation-details-9c261108e28a
     */
    private IEnumerable<(string Token, int VocabularyIndex)> TokenizeSubwords(string word)
    {
        if (this.vocabulary.Contains(word))
        {
            return new (string, int)[]
            {
                (word, this.vocabulary.IndexOf(word))
            };
        }

        var tokens = new List<(string, int)>();
        var remaining = word;

        while (!string.IsNullOrEmpty(remaining) && remaining.Length > 2)
        {
            var prefix = this.vocabulary
                .Where(remaining.StartsWith)
                .MaxBy(o => o.Length);

            if (prefix is null)
            {
                tokens.Add((DefaultTokens.Unknown, this.vocabulary.IndexOf(DefaultTokens.Unknown)));

                return tokens;
            }

            var replaced = remaining.Replace(prefix, "##");
            
            if (replaced.Length == remaining.Length)
            {
                break;
            }

            remaining = replaced;

            tokens.Add((prefix, this.vocabulary.IndexOf(prefix)));
        }

        if (!string.IsNullOrWhiteSpace(word) && tokens.Count == 0)
        {
            tokens.Add((DefaultTokens.Unknown, this.vocabulary.IndexOf(DefaultTokens.Unknown)));
        }

        return tokens;
    }

    private static IEnumerable<string> TokenizeSentence(string text)
    {
        // remove spaces and split the , . : ; 
        return text
            .Split([" ", "   ", "\r\n"], StringSplitOptions.None)
            .SelectMany(o => o.SplitAndKeep(".,;:\\/?!#$%()=+-*\"'–_`<>&^@{}[]|~'".ToArray()))
            .Select(o => o.ToLower());
    }
}