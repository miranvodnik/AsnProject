//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule yield-statement
	//

	[DataContract]
	public class	yield_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule yield-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule yield-statement
		{
			g_yield_statement_1 = 1,	// yield return expression ';'

			g_yield_statement_2 = 2,	// yield break ';'

		};
		#endregion
		#region production markers associated with the syntax rule yield-statement

		// markers associated with production: yield-statement -> yield return expression ';'

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};

		// markers associated with production: yield-statement -> yield break ';'

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule yield-statement

		// Constructor declaration(s) associated with production(s) of syntax rule yield-statement

		//
		// Constructor associated with the following production(s)
		// yield-statement -> yield return expression ';'

		//

		public yield_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._yield_statement_ID, (uint) production_kind.g_yield_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_yield = p_token;
			children[1] = m_return = p_token_1;
			children[2] = m_expression = p_expression;
			children[3] = m_semicolon = p_token_2;
		}

		//
		// Constructor associated with the following production(s)
		// yield-statement -> yield break ';'

		//

		public yield_statement (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._yield_statement_ID, (uint) production_kind.g_yield_statement_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_yield = p_token;
			children[1] = m_break = p_token_1;
			children[2] = m_semicolon = p_token_2;
		}

		public yield_statement () { }

		// Copy constructor

		public yield_statement (yield_statement p_yield_statement) : base (p_yield_statement.id, p_yield_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_yield_statement.appInfo;
			switch ((production_kind) p_yield_statement.kind)
			{
				case production_kind.g_yield_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_yield = (p_yield_statement.m_yield != null) ? new SyntaxTreeToken (p_yield_statement.m_yield) : null) != null) m_yield.parent = this;
					if ((children [1] = m_return = (p_yield_statement.m_return != null) ? new SyntaxTreeToken (p_yield_statement.m_return) : null) != null) m_return.parent = this;
					if ((children [2] = m_expression = (p_yield_statement.m_expression != null) ? new expression (p_yield_statement.m_expression) : null) != null) m_expression.parent = this;
					if ((children [3] = m_semicolon = (p_yield_statement.m_semicolon != null) ? new SyntaxTreeToken (p_yield_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				case production_kind.g_yield_statement_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_yield = (p_yield_statement.m_yield != null) ? new SyntaxTreeToken (p_yield_statement.m_yield) : null) != null) m_yield.parent = this;
					if ((children [1] = m_break = (p_yield_statement.m_break != null) ? new SyntaxTreeToken (p_yield_statement.m_break) : null) != null) m_break.parent = this;
					if ((children [2] = m_semicolon = (p_yield_statement.m_semicolon != null) ? new SyntaxTreeToken (p_yield_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "yield_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new yield_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_yield?.Dispose ();
			m_return?.Dispose ();
			m_expression?.Dispose ();
			m_semicolon?.Dispose ();
			m_break?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule yield-statement

		// Content changing function(s) associated with production(s) of syntax rule yield-statement

		//
		// Content changing function associated with following production(s)
		// yield-statement -> yield return expression ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_yield_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_yield = p_token;
			children [1] = m_return = p_token_1;
			children [2] = m_expression = p_expression;
			children [3] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// yield-statement -> yield break ';'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_yield_statement_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_yield = p_token;
			children [1] = m_break = p_token_1;
			children [2] = m_semicolon = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule yield-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_yield != null) && m_yield.checkInclusion (element) ||
				(m_return != null) && m_return.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				(m_break != null) && m_break.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule yield-statement

		//
		// emit production tree node associated with any production of syntax rule yield-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_yield_statement_1:
					// emit syntax tree node associated with production
					// yield-statement: yield return expression ';'

					s += m_yield.Emit (depth - 1);
					s += " ";
					s += m_return.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
				case production_kind.g_yield_statement_2:
					// emit syntax tree node associated with production
					// yield-statement: yield break ';'

					s += m_yield.Emit (depth - 1);
					s += " ";
					s += m_break.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule yield-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "yield_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_yield_statement_1:
					// emit syntax tree node associated with production
					// yield-statement: yield return expression ';'

					s += "yield";
					s += ' ';
					s += "return";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
				case production_kind.g_yield_statement_2:
					// emit syntax tree node associated with production
					// yield-statement: yield break ';'

					s += "yield";
					s += ' ';
					s += "break";
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule yield-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule yield-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			yield_statement.production_kind kind = (yield_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case yield_statement.production_kind.g_yield_statement_1:
					// traverse syntax tree node associated with production
					// yield-statement: yield return expression ';'

						m_yield.Visit (visitor, appData);
						m_return.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
				case yield_statement.production_kind.g_yield_statement_2:
					// traverse syntax tree node associated with production
					// yield-statement: yield break ';'

						m_yield.Visit (visitor, appData);
						m_break.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_yield?.reparent (this);
			m_return?.reparent (this);
			m_expression?.reparent (this);
			m_semicolon?.reparent (this);
			m_break?.reparent (this);
		}

		//
		// initialize object associated with syntax rule yield-statement
		//

		public void _init ()
		{
			m_yield = null;
			m_return = null;
			m_expression = null;
			m_semicolon = null;
			m_break = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule yield-statement

		// counter of all nodes associated with syntax rule yield-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule yield-statement
		[DataMember (Name = "m_yield")] public SyntaxTreeToken m_yield { get; private set; }
		[DataMember (Name = "m_return")] public SyntaxTreeToken m_return { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		[DataMember (Name = "m_break")] public SyntaxTreeToken m_break { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule yield-statement

		// delegate function (callback) prototype associated with syntax rule yield-statement
		public delegate bool yield_statement_Callback (SyntaxTreeCallbackReason reason, yield_statement.production_kind kind, yield_statement p_yield_statement);

		// event associated with syntax rule yield-statement
		public event yield_statement_Callback yield_statement_Event;

		// event trigger associated with syntax rule yield-statement
		public bool Raise_yield_statement_Event (SyntaxTreeCallbackReason reason, yield_statement.production_kind kind, yield_statement p_yield_statement)
		{
			bool? status = yield_statement_Event?.Invoke (reason, kind, p_yield_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule yield-statement
		//
		// traverse syntax tree node associated with any production of syntax rule yield-statement
		//

		public void Traverse (yield_statement p_yield_statement)
		{
			if (p_yield_statement.isLocked())
				return;
			p_yield_statement.dolock();
			yield_statement.production_kind kind = (yield_statement.production_kind) p_yield_statement.kind;
			p_yield_statement.turn_reset ();
			if (Raise_yield_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_yield_statement))
			switch (kind)
			{
				case yield_statement.production_kind.g_yield_statement_1:
					// traverse syntax tree node associated with production
					// yield-statement: yield return expression ';'

					if (Raise_yield_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_yield_statement))
						Traverse (p_yield_statement.m_expression);
					p_yield_statement.turn_inc ();
					Raise_yield_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_yield_statement);
				break;
				case yield_statement.production_kind.g_yield_statement_2:
					// traverse syntax tree node associated with production
					// yield-statement: yield break ';'

				break;
			}
			Raise_yield_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_yield_statement);
			p_yield_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule yield-statement
		//

		public void TraverseCommon (yield_statement p_yield_statement)
		{
			yield_statement.production_kind kind = (yield_statement.production_kind) p_yield_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_yield_statement))
			switch (kind)
			{
				case yield_statement.production_kind.g_yield_statement_1:
					// traverse syntax tree node associated with production
					// yield-statement: yield return expression ';'

						TraverseCommon (p_yield_statement.m_yield);
						TraverseCommon (p_yield_statement.m_return);
						TraverseCommon (p_yield_statement.m_expression);
						TraverseCommon (p_yield_statement.m_semicolon);
				break;
				case yield_statement.production_kind.g_yield_statement_2:
					// traverse syntax tree node associated with production
					// yield-statement: yield break ';'

						TraverseCommon (p_yield_statement.m_yield);
						TraverseCommon (p_yield_statement.m_break);
						TraverseCommon (p_yield_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_yield_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule yield-statement

		//
		// create syntax tree node associated with production
		// yield-statement: yield return expression ';'

		//

		public yield_statement yield_statement_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			yield_statement p_yield_statement_ref = new yield_statement(p_token, p_token_1, p_expression, p_token_2);
			p_token.parent = p_yield_statement_ref;
			p_token_1.parent = p_yield_statement_ref;
			p_expression.parent = p_yield_statement_ref;
			p_token_2.parent = p_yield_statement_ref;
			Raise_yield_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, yield_statement.production_kind.g_yield_statement_1, p_yield_statement_ref);
			return p_yield_statement_ref;
		}

		//
		// create syntax tree node associated with production
		// yield-statement: yield break ';'

		//

		public yield_statement yield_statement_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, SyntaxTreeToken p_token_2)
		{
			yield_statement p_yield_statement_ref = new yield_statement(p_token, p_token_1, p_token_2);
			p_token.parent = p_yield_statement_ref;
			p_token_1.parent = p_yield_statement_ref;
			p_token_2.parent = p_yield_statement_ref;
			Raise_yield_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, yield_statement.production_kind.g_yield_statement_2, p_yield_statement_ref);
			return p_yield_statement_ref;
		}
		#endregion
	};
}
