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
	// class associated with syntax rule checked-expression
	//

	[DataContract]
	public class	checked_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule checked-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule checked-expression
		{
			g_checked_expression_1 = 1,	// checked '(' expression ')'

		};
		#endregion
		#region production markers associated with the syntax rule checked-expression

		// markers associated with production: checked-expression -> checked '(' expression ')'

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule checked-expression

		// Constructor declaration(s) associated with production(s) of syntax rule checked-expression

		//
		// Constructor associated with the following production(s)
		// checked-expression -> checked '(' expression ')'

		//

		public checked_expression (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._checked_expression_ID, (uint) production_kind.g_checked_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_checked = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_expression = p_expression;
			children[3] = m_rrb = p_token_2;
		}

		public checked_expression () { }

		// Copy constructor

		public checked_expression (checked_expression p_checked_expression) : base (p_checked_expression.id, p_checked_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_checked_expression.appInfo;
			switch ((production_kind) p_checked_expression.kind)
			{
				case production_kind.g_checked_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_checked = (p_checked_expression.m_checked != null) ? new SyntaxTreeToken (p_checked_expression.m_checked) : null) != null) m_checked.parent = this;
					if ((children [1] = m_lrb = (p_checked_expression.m_lrb != null) ? new SyntaxTreeToken (p_checked_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_expression = (p_checked_expression.m_expression != null) ? new expression (p_checked_expression.m_expression) : null) != null) m_expression.parent = this;
					if ((children [3] = m_rrb = (p_checked_expression.m_rrb != null) ? new SyntaxTreeToken (p_checked_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "checked_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new checked_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_checked?.Dispose ();
			m_lrb?.Dispose ();
			m_expression?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule checked-expression

		// Content changing function(s) associated with production(s) of syntax rule checked-expression

		//
		// Content changing function associated with following production(s)
		// checked-expression -> checked '(' expression ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_checked_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_checked = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_expression = p_expression;
			children [3] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule checked-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_checked != null) && m_checked.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule checked-expression

		//
		// emit production tree node associated with any production of syntax rule checked-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_checked_expression_1:
					// emit syntax tree node associated with production
					// checked-expression: checked '(' expression ')'

					s += m_checked.Emit (depth - 1);
					s += " ";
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
		// emit production tree node associated with any production of syntax rule checked-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "checked_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_checked_expression_1:
					// emit syntax tree node associated with production
					// checked-expression: checked '(' expression ')'

					s += "checked";
					s += ' ';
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule checked-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule checked-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			checked_expression.production_kind kind = (checked_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case checked_expression.production_kind.g_checked_expression_1:
					// traverse syntax tree node associated with production
					// checked-expression: checked '(' expression ')'

						m_checked.Visit (visitor, appData);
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

			m_checked?.reparent (this);
			m_lrb?.reparent (this);
			m_expression?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule checked-expression
		//

		public void _init ()
		{
			m_checked = null;
			m_lrb = null;
			m_expression = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule checked-expression

		// counter of all nodes associated with syntax rule checked-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule checked-expression
		[DataMember (Name = "m_checked")] public SyntaxTreeToken m_checked { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule checked-expression

		// delegate function (callback) prototype associated with syntax rule checked-expression
		public delegate bool checked_expression_Callback (SyntaxTreeCallbackReason reason, checked_expression.production_kind kind, checked_expression p_checked_expression);

		// event associated with syntax rule checked-expression
		public event checked_expression_Callback checked_expression_Event;

		// event trigger associated with syntax rule checked-expression
		public bool Raise_checked_expression_Event (SyntaxTreeCallbackReason reason, checked_expression.production_kind kind, checked_expression p_checked_expression)
		{
			bool? status = checked_expression_Event?.Invoke (reason, kind, p_checked_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule checked-expression
		//
		// traverse syntax tree node associated with any production of syntax rule checked-expression
		//

		public void Traverse (checked_expression p_checked_expression)
		{
			if (p_checked_expression.isLocked())
				return;
			p_checked_expression.dolock();
			checked_expression.production_kind kind = (checked_expression.production_kind) p_checked_expression.kind;
			p_checked_expression.turn_reset ();
			if (Raise_checked_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_checked_expression))
			switch (kind)
			{
				case checked_expression.production_kind.g_checked_expression_1:
					// traverse syntax tree node associated with production
					// checked-expression: checked '(' expression ')'

					if (Raise_checked_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_checked_expression))
						Traverse (p_checked_expression.m_expression);
					p_checked_expression.turn_inc ();
					Raise_checked_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_checked_expression);
				break;
			}
			Raise_checked_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_checked_expression);
			p_checked_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule checked-expression
		//

		public void TraverseCommon (checked_expression p_checked_expression)
		{
			checked_expression.production_kind kind = (checked_expression.production_kind) p_checked_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_checked_expression))
			switch (kind)
			{
				case checked_expression.production_kind.g_checked_expression_1:
					// traverse syntax tree node associated with production
					// checked-expression: checked '(' expression ')'

						TraverseCommon (p_checked_expression.m_checked);
						TraverseCommon (p_checked_expression.m_lrb);
						TraverseCommon (p_checked_expression.m_expression);
						TraverseCommon (p_checked_expression.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_checked_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule checked-expression

		//
		// create syntax tree node associated with production
		// checked-expression: checked '(' expression ')'

		//

		public checked_expression checked_expression_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			checked_expression p_checked_expression_ref = new checked_expression(p_token, p_token_1, p_expression, p_token_2);
			p_token.parent = p_checked_expression_ref;
			p_token_1.parent = p_checked_expression_ref;
			p_expression.parent = p_checked_expression_ref;
			p_token_2.parent = p_checked_expression_ref;
			Raise_checked_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, checked_expression.production_kind.g_checked_expression_1, p_checked_expression_ref);
			return p_checked_expression_ref;
		}
		#endregion
	};
}
