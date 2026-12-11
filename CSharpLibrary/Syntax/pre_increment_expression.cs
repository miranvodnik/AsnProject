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
	// class associated with syntax rule pre-increment-expression
	//

	[DataContract]
	public class	pre_increment_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule pre-increment-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule pre-increment-expression
		{
			g_pre_increment_expression_1 = 1,	// '++' unary-expression

		};
		#endregion
		#region production markers associated with the syntax rule pre-increment-expression

		// markers associated with production: pre-increment-expression -> '++' unary-expression

		public enum production_marker_1 : ushort
		{
			m_unary_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule pre-increment-expression

		// Constructor declaration(s) associated with production(s) of syntax rule pre-increment-expression

		//
		// Constructor associated with the following production(s)
		// pre-increment-expression -> '++' unary-expression

		//

		public pre_increment_expression (SyntaxTreeToken p_token, unary_expression p_unary_expression) : base ((uint) ProductionID._pre_increment_expression_ID, (uint) production_kind.g_pre_increment_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_uinc_op = p_token;
			children[1] = m_unary_expression = p_unary_expression;
		}

		public pre_increment_expression () { }

		// Copy constructor

		public pre_increment_expression (pre_increment_expression p_pre_increment_expression) : base (p_pre_increment_expression.id, p_pre_increment_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_pre_increment_expression.appInfo;
			switch ((production_kind) p_pre_increment_expression.kind)
			{
				case production_kind.g_pre_increment_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_uinc_op = (p_pre_increment_expression.m_uinc_op != null) ? new SyntaxTreeToken (p_pre_increment_expression.m_uinc_op) : null) != null) m_uinc_op.parent = this;
					if ((children [1] = m_unary_expression = (p_pre_increment_expression.m_unary_expression != null) ? new unary_expression (p_pre_increment_expression.m_unary_expression) : null) != null) m_unary_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "pre_increment_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new pre_increment_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_uinc_op?.Dispose ();
			m_unary_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule pre-increment-expression

		// Content changing function(s) associated with production(s) of syntax rule pre-increment-expression

		//
		// Content changing function associated with following production(s)
		// pre-increment-expression -> '++' unary-expression

		//

		public void change(SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_pre_increment_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_uinc_op = p_token;
			children [1] = m_unary_expression = p_unary_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule pre-increment-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_uinc_op != null) && m_uinc_op.checkInclusion (element) ||
				(m_unary_expression != null) && m_unary_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule pre-increment-expression

		//
		// emit production tree node associated with any production of syntax rule pre-increment-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_pre_increment_expression_1:
					// emit syntax tree node associated with production
					// pre-increment-expression: '++' unary-expression

					s += m_uinc_op.Emit (depth - 1);
					s += " ";
					s += m_unary_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule pre-increment-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "pre_increment_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_pre_increment_expression_1:
					// emit syntax tree node associated with production
					// pre-increment-expression: '++' unary-expression

					s += "uinc_op";
					s += ' ';
					s += m_unary_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule pre-increment-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule pre-increment-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			pre_increment_expression.production_kind kind = (pre_increment_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case pre_increment_expression.production_kind.g_pre_increment_expression_1:
					// traverse syntax tree node associated with production
					// pre-increment-expression: '++' unary-expression

						m_uinc_op.Visit (visitor, appData);
						m_unary_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_uinc_op?.reparent (this);
			m_unary_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule pre-increment-expression
		//

		public void _init ()
		{
			m_uinc_op = null;
			m_unary_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule pre-increment-expression

		// counter of all nodes associated with syntax rule pre-increment-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule pre-increment-expression
		[DataMember (Name = "m_uinc_op")] public SyntaxTreeToken m_uinc_op { get; private set; }
		[DataMember (Name = "m_unary_expression")] public unary_expression m_unary_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule pre-increment-expression

		// delegate function (callback) prototype associated with syntax rule pre-increment-expression
		public delegate bool pre_increment_expression_Callback (SyntaxTreeCallbackReason reason, pre_increment_expression.production_kind kind, pre_increment_expression p_pre_increment_expression);

		// event associated with syntax rule pre-increment-expression
		public event pre_increment_expression_Callback pre_increment_expression_Event;

		// event trigger associated with syntax rule pre-increment-expression
		public bool Raise_pre_increment_expression_Event (SyntaxTreeCallbackReason reason, pre_increment_expression.production_kind kind, pre_increment_expression p_pre_increment_expression)
		{
			bool? status = pre_increment_expression_Event?.Invoke (reason, kind, p_pre_increment_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule pre-increment-expression
		//
		// traverse syntax tree node associated with any production of syntax rule pre-increment-expression
		//

		public void Traverse (pre_increment_expression p_pre_increment_expression)
		{
			if (p_pre_increment_expression.isLocked())
				return;
			p_pre_increment_expression.dolock();
			pre_increment_expression.production_kind kind = (pre_increment_expression.production_kind) p_pre_increment_expression.kind;
			p_pre_increment_expression.turn_reset ();
			if (Raise_pre_increment_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_pre_increment_expression))
			switch (kind)
			{
				case pre_increment_expression.production_kind.g_pre_increment_expression_1:
					// traverse syntax tree node associated with production
					// pre-increment-expression: '++' unary-expression

					if (Raise_pre_increment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pre_increment_expression))
						Traverse (p_pre_increment_expression.m_unary_expression);
					p_pre_increment_expression.turn_inc ();
					Raise_pre_increment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_pre_increment_expression);
				break;
			}
			Raise_pre_increment_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_pre_increment_expression);
			p_pre_increment_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule pre-increment-expression
		//

		public void TraverseCommon (pre_increment_expression p_pre_increment_expression)
		{
			pre_increment_expression.production_kind kind = (pre_increment_expression.production_kind) p_pre_increment_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_pre_increment_expression))
			switch (kind)
			{
				case pre_increment_expression.production_kind.g_pre_increment_expression_1:
					// traverse syntax tree node associated with production
					// pre-increment-expression: '++' unary-expression

						TraverseCommon (p_pre_increment_expression.m_uinc_op);
						TraverseCommon (p_pre_increment_expression.m_unary_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_pre_increment_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule pre-increment-expression

		//
		// create syntax tree node associated with production
		// pre-increment-expression: '++' unary-expression

		//

		public pre_increment_expression pre_increment_expression_1 (SyntaxTreeToken p_token, unary_expression p_unary_expression)
		{
			pre_increment_expression p_pre_increment_expression_ref = new pre_increment_expression(p_token, p_unary_expression);
			p_token.parent = p_pre_increment_expression_ref;
			p_unary_expression.parent = p_pre_increment_expression_ref;
			Raise_pre_increment_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, pre_increment_expression.production_kind.g_pre_increment_expression_1, p_pre_increment_expression_ref);
			return p_pre_increment_expression_ref;
		}
		#endregion
	};
}
