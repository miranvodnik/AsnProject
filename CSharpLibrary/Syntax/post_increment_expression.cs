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
	// class associated with syntax rule post-increment-expression
	//

	[DataContract]
	public class	post_increment_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule post-increment-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule post-increment-expression
		{
			g_post_increment_expression_1 = 1,	// primary-expression '++'

		};
		#endregion
		#region production markers associated with the syntax rule post-increment-expression

		// markers associated with production: post-increment-expression -> primary-expression '++'

		public enum production_marker_1 : ushort
		{
			m_primary_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule post-increment-expression

		// Constructor declaration(s) associated with production(s) of syntax rule post-increment-expression

		//
		// Constructor associated with the following production(s)
		// post-increment-expression -> primary-expression '++'

		//

		public post_increment_expression (primary_expression p_primary_expression, SyntaxTreeToken p_token) : base ((uint) ProductionID._post_increment_expression_ID, (uint) production_kind.g_post_increment_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_primary_expression = p_primary_expression;
			children[1] = m_uinc_op = p_token;
		}

		public post_increment_expression () { }

		// Copy constructor

		public post_increment_expression (post_increment_expression p_post_increment_expression) : base (p_post_increment_expression.id, p_post_increment_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_post_increment_expression.appInfo;
			switch ((production_kind) p_post_increment_expression.kind)
			{
				case production_kind.g_post_increment_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_primary_expression = (p_post_increment_expression.m_primary_expression != null) ? new primary_expression (p_post_increment_expression.m_primary_expression) : null) != null) m_primary_expression.parent = this;
					if ((children [1] = m_uinc_op = (p_post_increment_expression.m_uinc_op != null) ? new SyntaxTreeToken (p_post_increment_expression.m_uinc_op) : null) != null) m_uinc_op.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "post_increment_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new post_increment_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_expression?.Dispose ();
			m_uinc_op?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule post-increment-expression

		// Content changing function(s) associated with production(s) of syntax rule post-increment-expression

		//
		// Content changing function associated with following production(s)
		// post-increment-expression -> primary-expression '++'

		//

		public void change(primary_expression p_primary_expression, SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_post_increment_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_primary_expression = p_primary_expression;
			children [1] = m_uinc_op = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule post-increment-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_expression != null) && m_primary_expression.checkInclusion (element) ||
				(m_uinc_op != null) && m_uinc_op.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule post-increment-expression

		//
		// emit production tree node associated with any production of syntax rule post-increment-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_post_increment_expression_1:
					// emit syntax tree node associated with production
					// post-increment-expression: primary-expression '++'

					s += m_primary_expression.Emit (depth - 1);
					s += " ";
					s += m_uinc_op.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule post-increment-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "post_increment_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_post_increment_expression_1:
					// emit syntax tree node associated with production
					// post-increment-expression: primary-expression '++'

					s += m_primary_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "uinc_op";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule post-increment-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule post-increment-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			post_increment_expression.production_kind kind = (post_increment_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case post_increment_expression.production_kind.g_post_increment_expression_1:
					// traverse syntax tree node associated with production
					// post-increment-expression: primary-expression '++'

						m_primary_expression.Visit (visitor, appData);
						m_uinc_op.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_expression?.reparent (this);
			m_uinc_op?.reparent (this);
		}

		//
		// initialize object associated with syntax rule post-increment-expression
		//

		public void _init ()
		{
			m_primary_expression = null;
			m_uinc_op = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule post-increment-expression

		// counter of all nodes associated with syntax rule post-increment-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule post-increment-expression
		[DataMember (Name = "m_primary_expression")] public primary_expression m_primary_expression { get; private set; }
		[DataMember (Name = "m_uinc_op")] public SyntaxTreeToken m_uinc_op { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule post-increment-expression

		// delegate function (callback) prototype associated with syntax rule post-increment-expression
		public delegate bool post_increment_expression_Callback (SyntaxTreeCallbackReason reason, post_increment_expression.production_kind kind, post_increment_expression p_post_increment_expression);

		// event associated with syntax rule post-increment-expression
		public event post_increment_expression_Callback post_increment_expression_Event;

		// event trigger associated with syntax rule post-increment-expression
		public bool Raise_post_increment_expression_Event (SyntaxTreeCallbackReason reason, post_increment_expression.production_kind kind, post_increment_expression p_post_increment_expression)
		{
			bool? status = post_increment_expression_Event?.Invoke (reason, kind, p_post_increment_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule post-increment-expression
		//
		// traverse syntax tree node associated with any production of syntax rule post-increment-expression
		//

		public void Traverse (post_increment_expression p_post_increment_expression)
		{
			if (p_post_increment_expression.isLocked())
				return;
			p_post_increment_expression.dolock();
			post_increment_expression.production_kind kind = (post_increment_expression.production_kind) p_post_increment_expression.kind;
			p_post_increment_expression.turn_reset ();
			if (Raise_post_increment_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_post_increment_expression))
			switch (kind)
			{
				case post_increment_expression.production_kind.g_post_increment_expression_1:
					// traverse syntax tree node associated with production
					// post-increment-expression: primary-expression '++'

					if (Raise_post_increment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_post_increment_expression))
						Traverse (p_post_increment_expression.m_primary_expression);
					p_post_increment_expression.turn_inc ();
					Raise_post_increment_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_post_increment_expression);
				break;
			}
			Raise_post_increment_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_post_increment_expression);
			p_post_increment_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule post-increment-expression
		//

		public void TraverseCommon (post_increment_expression p_post_increment_expression)
		{
			post_increment_expression.production_kind kind = (post_increment_expression.production_kind) p_post_increment_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_post_increment_expression))
			switch (kind)
			{
				case post_increment_expression.production_kind.g_post_increment_expression_1:
					// traverse syntax tree node associated with production
					// post-increment-expression: primary-expression '++'

						TraverseCommon (p_post_increment_expression.m_primary_expression);
						TraverseCommon (p_post_increment_expression.m_uinc_op);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_post_increment_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule post-increment-expression

		//
		// create syntax tree node associated with production
		// post-increment-expression: primary-expression '++'

		//

		public post_increment_expression post_increment_expression_1 (primary_expression p_primary_expression, SyntaxTreeToken p_token)
		{
			post_increment_expression p_post_increment_expression_ref = new post_increment_expression(p_primary_expression, p_token);
			p_primary_expression.parent = p_post_increment_expression_ref;
			p_token.parent = p_post_increment_expression_ref;
			Raise_post_increment_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, post_increment_expression.production_kind.g_post_increment_expression_1, p_post_increment_expression_ref);
			return p_post_increment_expression_ref;
		}
		#endregion
	};
}
