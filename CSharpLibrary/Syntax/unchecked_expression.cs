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
	// class associated with syntax rule unchecked-expression
	//

	[DataContract]
	public class	unchecked_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule unchecked-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule unchecked-expression
		{
			g_unchecked_expression_1 = 1,	// unchecked '(' expression ')'

		};
		#endregion
		#region production markers associated with the syntax rule unchecked-expression

		// markers associated with production: unchecked-expression -> unchecked '(' expression ')'

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule unchecked-expression

		// Constructor declaration(s) associated with production(s) of syntax rule unchecked-expression

		//
		// Constructor associated with the following production(s)
		// unchecked-expression -> unchecked '(' expression ')'

		//

		public unchecked_expression (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2) : base ((uint) ProductionID._unchecked_expression_ID, (uint) production_kind.g_unchecked_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_unchecked = p_token;
			children[1] = m_lrb = p_token_1;
			children[2] = m_expression = p_expression;
			children[3] = m_rrb = p_token_2;
		}

		public unchecked_expression () { }

		// Copy constructor

		public unchecked_expression (unchecked_expression p_unchecked_expression) : base (p_unchecked_expression.id, p_unchecked_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_unchecked_expression.appInfo;
			switch ((production_kind) p_unchecked_expression.kind)
			{
				case production_kind.g_unchecked_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_unchecked = (p_unchecked_expression.m_unchecked != null) ? new SyntaxTreeToken (p_unchecked_expression.m_unchecked) : null) != null) m_unchecked.parent = this;
					if ((children [1] = m_lrb = (p_unchecked_expression.m_lrb != null) ? new SyntaxTreeToken (p_unchecked_expression.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [2] = m_expression = (p_unchecked_expression.m_expression != null) ? new expression (p_unchecked_expression.m_expression) : null) != null) m_expression.parent = this;
					if ((children [3] = m_rrb = (p_unchecked_expression.m_rrb != null) ? new SyntaxTreeToken (p_unchecked_expression.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "unchecked_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new unchecked_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_unchecked?.Dispose ();
			m_lrb?.Dispose ();
			m_expression?.Dispose ();
			m_rrb?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule unchecked-expression

		// Content changing function(s) associated with production(s) of syntax rule unchecked-expression

		//
		// Content changing function associated with following production(s)
		// unchecked-expression -> unchecked '(' expression ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			_init ();
			this.kind = (uint) production_kind.g_unchecked_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_unchecked = p_token;
			children [1] = m_lrb = p_token_1;
			children [2] = m_expression = p_expression;
			children [3] = m_rrb = p_token_2;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule unchecked-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_unchecked != null) && m_unchecked.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule unchecked-expression

		//
		// emit production tree node associated with any production of syntax rule unchecked-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_unchecked_expression_1:
					// emit syntax tree node associated with production
					// unchecked-expression: unchecked '(' expression ')'

					s += m_unchecked.Emit (depth - 1);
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
		// emit production tree node associated with any production of syntax rule unchecked-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "unchecked_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_unchecked_expression_1:
					// emit syntax tree node associated with production
					// unchecked-expression: unchecked '(' expression ')'

					s += "unchecked";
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
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule unchecked-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule unchecked-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			unchecked_expression.production_kind kind = (unchecked_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case unchecked_expression.production_kind.g_unchecked_expression_1:
					// traverse syntax tree node associated with production
					// unchecked-expression: unchecked '(' expression ')'

						m_unchecked.Visit (visitor, appData);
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

			m_unchecked?.reparent (this);
			m_lrb?.reparent (this);
			m_expression?.reparent (this);
			m_rrb?.reparent (this);
		}

		//
		// initialize object associated with syntax rule unchecked-expression
		//

		public void _init ()
		{
			m_unchecked = null;
			m_lrb = null;
			m_expression = null;
			m_rrb = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule unchecked-expression

		// counter of all nodes associated with syntax rule unchecked-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule unchecked-expression
		[DataMember (Name = "m_unchecked")] public SyntaxTreeToken m_unchecked { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule unchecked-expression

		// delegate function (callback) prototype associated with syntax rule unchecked-expression
		public delegate bool unchecked_expression_Callback (SyntaxTreeCallbackReason reason, unchecked_expression.production_kind kind, unchecked_expression p_unchecked_expression);

		// event associated with syntax rule unchecked-expression
		public event unchecked_expression_Callback unchecked_expression_Event;

		// event trigger associated with syntax rule unchecked-expression
		public bool Raise_unchecked_expression_Event (SyntaxTreeCallbackReason reason, unchecked_expression.production_kind kind, unchecked_expression p_unchecked_expression)
		{
			bool? status = unchecked_expression_Event?.Invoke (reason, kind, p_unchecked_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule unchecked-expression
		//
		// traverse syntax tree node associated with any production of syntax rule unchecked-expression
		//

		public void Traverse (unchecked_expression p_unchecked_expression)
		{
			if (p_unchecked_expression.isLocked())
				return;
			p_unchecked_expression.dolock();
			unchecked_expression.production_kind kind = (unchecked_expression.production_kind) p_unchecked_expression.kind;
			p_unchecked_expression.turn_reset ();
			if (Raise_unchecked_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_unchecked_expression))
			switch (kind)
			{
				case unchecked_expression.production_kind.g_unchecked_expression_1:
					// traverse syntax tree node associated with production
					// unchecked-expression: unchecked '(' expression ')'

					if (Raise_unchecked_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unchecked_expression))
						Traverse (p_unchecked_expression.m_expression);
					p_unchecked_expression.turn_inc ();
					Raise_unchecked_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_unchecked_expression);
				break;
			}
			Raise_unchecked_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_unchecked_expression);
			p_unchecked_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule unchecked-expression
		//

		public void TraverseCommon (unchecked_expression p_unchecked_expression)
		{
			unchecked_expression.production_kind kind = (unchecked_expression.production_kind) p_unchecked_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_unchecked_expression))
			switch (kind)
			{
				case unchecked_expression.production_kind.g_unchecked_expression_1:
					// traverse syntax tree node associated with production
					// unchecked-expression: unchecked '(' expression ')'

						TraverseCommon (p_unchecked_expression.m_unchecked);
						TraverseCommon (p_unchecked_expression.m_lrb);
						TraverseCommon (p_unchecked_expression.m_expression);
						TraverseCommon (p_unchecked_expression.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_unchecked_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule unchecked-expression

		//
		// create syntax tree node associated with production
		// unchecked-expression: unchecked '(' expression ')'

		//

		public unchecked_expression unchecked_expression_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, expression p_expression, SyntaxTreeToken p_token_2)
		{
			unchecked_expression p_unchecked_expression_ref = new unchecked_expression(p_token, p_token_1, p_expression, p_token_2);
			p_token.parent = p_unchecked_expression_ref;
			p_token_1.parent = p_unchecked_expression_ref;
			p_expression.parent = p_unchecked_expression_ref;
			p_token_2.parent = p_unchecked_expression_ref;
			Raise_unchecked_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, unchecked_expression.production_kind.g_unchecked_expression_1, p_unchecked_expression_ref);
			return p_unchecked_expression_ref;
		}
		#endregion
	};
}
