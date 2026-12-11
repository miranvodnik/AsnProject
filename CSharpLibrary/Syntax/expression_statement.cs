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
	// class associated with syntax rule expression-statement
	//

	[DataContract]
	public class	expression_statement : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule expression-statement
		public enum production_kind : ushort	// enumerated production(s) of syntax rule expression-statement
		{
			g_expression_statement_1 = 1,	// statement-expression ';'

		};
		#endregion
		#region production markers associated with the syntax rule expression-statement

		// markers associated with production: expression-statement -> statement-expression ';'

		public enum production_marker_1 : ushort
		{
			m_statement_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule expression-statement

		// Constructor declaration(s) associated with production(s) of syntax rule expression-statement

		//
		// Constructor associated with the following production(s)
		// expression-statement -> statement-expression ';'

		//

		public expression_statement (statement_expression p_statement_expression, SyntaxTreeToken p_token) : base ((uint) ProductionID._expression_statement_ID, (uint) production_kind.g_expression_statement_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_statement_expression = p_statement_expression;
			children[1] = m_semicolon = p_token;
		}

		public expression_statement () { }

		// Copy constructor

		public expression_statement (expression_statement p_expression_statement) : base (p_expression_statement.id, p_expression_statement.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_expression_statement.appInfo;
			switch ((production_kind) p_expression_statement.kind)
			{
				case production_kind.g_expression_statement_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_statement_expression = (p_expression_statement.m_statement_expression != null) ? new statement_expression (p_expression_statement.m_statement_expression) : null) != null) m_statement_expression.parent = this;
					if ((children [1] = m_semicolon = (p_expression_statement.m_semicolon != null) ? new SyntaxTreeToken (p_expression_statement.m_semicolon) : null) != null) m_semicolon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "expression_statement" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new expression_statement (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_statement_expression?.Dispose ();
			m_semicolon?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule expression-statement

		// Content changing function(s) associated with production(s) of syntax rule expression-statement

		//
		// Content changing function associated with following production(s)
		// expression-statement -> statement-expression ';'

		//

		public void change(statement_expression p_statement_expression, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_expression_statement_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_statement_expression = p_statement_expression;
			children [1] = m_semicolon = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule expression-statement
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_statement_expression != null) && m_statement_expression.checkInclusion (element) ||
				(m_semicolon != null) && m_semicolon.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule expression-statement

		//
		// emit production tree node associated with any production of syntax rule expression-statement
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_expression_statement_1:
					// emit syntax tree node associated with production
					// expression-statement: statement-expression ';'

					s += m_statement_expression.Emit (depth - 1);
					s += " ";
					s += m_semicolon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule expression-statement
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "expression_statement (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_expression_statement_1:
					// emit syntax tree node associated with production
					// expression-statement: statement-expression ';'

					s += m_statement_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "semicolon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule expression-statement

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule expression-statement with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			expression_statement.production_kind kind = (expression_statement.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case expression_statement.production_kind.g_expression_statement_1:
					// traverse syntax tree node associated with production
					// expression-statement: statement-expression ';'

						m_statement_expression.Visit (visitor, appData);
						m_semicolon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_statement_expression?.reparent (this);
			m_semicolon?.reparent (this);
		}

		//
		// initialize object associated with syntax rule expression-statement
		//

		public void _init ()
		{
			m_statement_expression = null;
			m_semicolon = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule expression-statement

		// counter of all nodes associated with syntax rule expression-statement
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule expression-statement
		[DataMember (Name = "m_statement_expression")] public statement_expression m_statement_expression { get; private set; }
		[DataMember (Name = "m_semicolon")] public SyntaxTreeToken m_semicolon { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule expression-statement

		// delegate function (callback) prototype associated with syntax rule expression-statement
		public delegate bool expression_statement_Callback (SyntaxTreeCallbackReason reason, expression_statement.production_kind kind, expression_statement p_expression_statement);

		// event associated with syntax rule expression-statement
		public event expression_statement_Callback expression_statement_Event;

		// event trigger associated with syntax rule expression-statement
		public bool Raise_expression_statement_Event (SyntaxTreeCallbackReason reason, expression_statement.production_kind kind, expression_statement p_expression_statement)
		{
			bool? status = expression_statement_Event?.Invoke (reason, kind, p_expression_statement);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule expression-statement
		//
		// traverse syntax tree node associated with any production of syntax rule expression-statement
		//

		public void Traverse (expression_statement p_expression_statement)
		{
			if (p_expression_statement.isLocked())
				return;
			p_expression_statement.dolock();
			expression_statement.production_kind kind = (expression_statement.production_kind) p_expression_statement.kind;
			p_expression_statement.turn_reset ();
			if (Raise_expression_statement_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_expression_statement))
			switch (kind)
			{
				case expression_statement.production_kind.g_expression_statement_1:
					// traverse syntax tree node associated with production
					// expression-statement: statement-expression ';'

					if (Raise_expression_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_expression_statement))
						Traverse (p_expression_statement.m_statement_expression);
					p_expression_statement.turn_inc ();
					Raise_expression_statement_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_expression_statement);
				break;
			}
			Raise_expression_statement_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_expression_statement);
			p_expression_statement.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule expression-statement
		//

		public void TraverseCommon (expression_statement p_expression_statement)
		{
			expression_statement.production_kind kind = (expression_statement.production_kind) p_expression_statement.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_expression_statement))
			switch (kind)
			{
				case expression_statement.production_kind.g_expression_statement_1:
					// traverse syntax tree node associated with production
					// expression-statement: statement-expression ';'

						TraverseCommon (p_expression_statement.m_statement_expression);
						TraverseCommon (p_expression_statement.m_semicolon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_expression_statement);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule expression-statement

		//
		// create syntax tree node associated with production
		// expression-statement: statement-expression ';'

		//

		public expression_statement expression_statement_1 (statement_expression p_statement_expression, SyntaxTreeToken p_token)
		{
			expression_statement p_expression_statement_ref = new expression_statement(p_statement_expression, p_token);
			p_statement_expression.parent = p_expression_statement_ref;
			p_token.parent = p_expression_statement_ref;
			Raise_expression_statement_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, expression_statement.production_kind.g_expression_statement_1, p_expression_statement_ref);
			return p_expression_statement_ref;
		}
		#endregion
	};
}
