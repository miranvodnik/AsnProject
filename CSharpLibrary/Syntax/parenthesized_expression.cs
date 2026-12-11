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
	// class associated with syntax rule parenthesized-expression
	//

	[DataContract]
	public class	parenthesized_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule parenthesized-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule parenthesized-expression
		{
			g_parenthesized_expression_1 = 1,	// '(' expression ')'

		};
		#endregion
		#region production markers associated with the syntax rule parenthesized-expression

		// markers associated with production: parenthesized-expression -> '(' expression ')'

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule parenthesized-expression

		// Constructor declaration(s) associated with production(s) of syntax rule parenthesized-expression

		//
		// Constructor associated with the following production(s)
		// parenthesized-expression -> '(' expression ')'

		//

		public parenthesized_expression (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._parenthesized_expression_ID, (uint) production_kind.g_parenthesized_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_expression = p_expression;
			children[2] = m_rrb = p_token_1;
		}

		public parenthesized_expression () { }

		// Copy constructor

		public parenthesized_expression (parenthesized_expression p_parenthesized_expression) : base (p_parenthesized_expression.id, p_parenthesized_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_parenthesized_expression.appInfo;
			switch ((production_kind) p_parenthesized_expression.kind)
			{
				case production_kind.g_parenthesized_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_parenthesized_expression.m_lrb != null) ? new SyntaxTreeToken (p_parenthesized_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_expression = (p_parenthesized_expression.m_expression != null) ? new expression (p_parenthesized_expression.m_expression) : null) != null) m_expression.parent = this;
					if ((children [2] = m_rrb = (p_parenthesized_expression.m_rrb != null) ? new SyntaxTreeToken (p_parenthesized_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "parenthesized_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new parenthesized_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_expression?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule parenthesized-expression

		// Content changing function(s) associated with production(s) of syntax rule parenthesized-expression

		//
		// Content changing function associated with following production(s)
		// parenthesized-expression -> '(' expression ')'

		//

		public void change(SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_parenthesized_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_expression = p_expression;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule parenthesized-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule parenthesized-expression

		//
		// emit production tree node associated with any production of syntax rule parenthesized-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_parenthesized_expression_1:
					// emit syntax tree node associated with production
					// parenthesized-expression: '(' expression ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule parenthesized-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "parenthesized_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_parenthesized_expression_1:
					// emit syntax tree node associated with production
					// parenthesized-expression: '(' expression ')'

					s += "lrb";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule parenthesized-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule parenthesized-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			parenthesized_expression.production_kind kind = (parenthesized_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case parenthesized_expression.production_kind.g_parenthesized_expression_1:
					// traverse syntax tree node associated with production
					// parenthesized-expression: '(' expression ')'

						m_lrb.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_expression?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule parenthesized-expression
		//

		public void _init ()
		{
			m_lrb = null;
			m_expression = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule parenthesized-expression

		// counter of all nodes associated with syntax rule parenthesized-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule parenthesized-expression
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule parenthesized-expression

		// delegate function (callback) prototype associated with syntax rule parenthesized-expression
		public delegate bool parenthesized_expression_Callback (SyntaxTreeCallbackReason reason, parenthesized_expression.production_kind kind, parenthesized_expression p_parenthesized_expression);

		// event associated with syntax rule parenthesized-expression
		public event parenthesized_expression_Callback parenthesized_expression_Event;

		// event trigger associated with syntax rule parenthesized-expression
		public bool Raise_parenthesized_expression_Event (SyntaxTreeCallbackReason reason, parenthesized_expression.production_kind kind, parenthesized_expression p_parenthesized_expression)
		{
			bool? status = parenthesized_expression_Event?.Invoke (reason, kind, p_parenthesized_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule parenthesized-expression
		//
		// traverse syntax tree node associated with any production of syntax rule parenthesized-expression
		//

		public void Traverse (parenthesized_expression p_parenthesized_expression)
		{
			if (p_parenthesized_expression.isLocked())
				return;
			p_parenthesized_expression.dolock();
			parenthesized_expression.production_kind kind = (parenthesized_expression.production_kind) p_parenthesized_expression.kind;
			p_parenthesized_expression.turn_reset ();
			if (Raise_parenthesized_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_parenthesized_expression))
			switch (kind)
			{
				case parenthesized_expression.production_kind.g_parenthesized_expression_1:
					// traverse syntax tree node associated with production
					// parenthesized-expression: '(' expression ')'

					if (Raise_parenthesized_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_parenthesized_expression))
						Traverse (p_parenthesized_expression.m_expression);
					p_parenthesized_expression.turn_inc ();
					Raise_parenthesized_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_parenthesized_expression);
				break;
			}
			Raise_parenthesized_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_parenthesized_expression);
			p_parenthesized_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule parenthesized-expression
		//

		public void TraverseCommon (parenthesized_expression p_parenthesized_expression)
		{
			parenthesized_expression.production_kind kind = (parenthesized_expression.production_kind) p_parenthesized_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_parenthesized_expression))
			switch (kind)
			{
				case parenthesized_expression.production_kind.g_parenthesized_expression_1:
					// traverse syntax tree node associated with production
					// parenthesized-expression: '(' expression ')'

						TraverseCommon (p_parenthesized_expression.m_lrb);
						TraverseCommon (p_parenthesized_expression.m_expression);
						TraverseCommon (p_parenthesized_expression.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_parenthesized_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule parenthesized-expression

		//
		// create syntax tree node associated with production
		// parenthesized-expression: '(' expression ')'

		//

		public parenthesized_expression parenthesized_expression_1 (SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1)
		{
			parenthesized_expression p_parenthesized_expression_ref = new parenthesized_expression(p_token, p_expression, p_token_1);
			p_token.parent = p_parenthesized_expression_ref;
			p_expression.parent = p_parenthesized_expression_ref;
			p_token_1.parent = p_parenthesized_expression_ref;
			Raise_parenthesized_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, parenthesized_expression.production_kind.g_parenthesized_expression_1, p_parenthesized_expression_ref);
			return p_parenthesized_expression_ref;
		}
		#endregion
	};
}
