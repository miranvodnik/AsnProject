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
	// class associated with syntax rule anonymous-method-expression
	//

	[DataContract]
	public class	anonymous_method_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule anonymous-method-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule anonymous-method-expression
		{
			g_anonymous_method_expression_1 = 1,	// async-optional delegate explicit-anonymous-function-signature-optional block

		};
		#endregion
		#region production markers associated with the syntax rule anonymous-method-expression

		// markers associated with production: anonymous-method-expression -> async-optional delegate explicit-anonymous-function-signature-optional block

		public enum production_marker_1 : ushort
		{
			m_async_optional,
			m_explicit_anonymous_function_signature_optional,
			m_block,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule anonymous-method-expression

		// Constructor declaration(s) associated with production(s) of syntax rule anonymous-method-expression

		//
		// Constructor associated with the following production(s)
		// anonymous-method-expression -> async-optional delegate explicit-anonymous-function-signature-optional block

		//

		public anonymous_method_expression (async_optional p_async_optional, SyntaxTreeToken p_token, explicit_anonymous_function_signature_optional p_explicit_anonymous_function_signature_optional, block p_block) : base ((uint) ProductionID._anonymous_method_expression_ID, (uint) production_kind.g_anonymous_method_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_async_optional = p_async_optional;
			children[1] = m_delegate = p_token;
			children[2] = m_explicit_anonymous_function_signature_optional = p_explicit_anonymous_function_signature_optional;
			children[3] = m_block = p_block;
		}

		public anonymous_method_expression () { }

		// Copy constructor

		public anonymous_method_expression (anonymous_method_expression p_anonymous_method_expression) : base (p_anonymous_method_expression.id, p_anonymous_method_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_anonymous_method_expression.appInfo;
			switch ((production_kind) p_anonymous_method_expression.kind)
			{
				case production_kind.g_anonymous_method_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_async_optional = (p_anonymous_method_expression.m_async_optional != null) ? new async_optional (p_anonymous_method_expression.m_async_optional) : null) != null) m_async_optional.parent = this;
					if ((children [1] = m_delegate = (p_anonymous_method_expression.m_delegate != null) ? new SyntaxTreeToken (p_anonymous_method_expression.m_delegate) : null) != null) m_delegate.parent = this;
					if ((children [2] = m_explicit_anonymous_function_signature_optional = (p_anonymous_method_expression.m_explicit_anonymous_function_signature_optional != null) ? new explicit_anonymous_function_signature_optional (p_anonymous_method_expression.m_explicit_anonymous_function_signature_optional) : null) != null) m_explicit_anonymous_function_signature_optional.parent = this;
					if ((children [3] = m_block = (p_anonymous_method_expression.m_block != null) ? new block (p_anonymous_method_expression.m_block) : null) != null) m_block.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "anonymous_method_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new anonymous_method_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_async_optional?.Dispose ();
			m_delegate?.Dispose ();
			m_explicit_anonymous_function_signature_optional?.Dispose ();
			m_block?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule anonymous-method-expression

		// Content changing function(s) associated with production(s) of syntax rule anonymous-method-expression

		//
		// Content changing function associated with following production(s)
		// anonymous-method-expression -> async-optional delegate explicit-anonymous-function-signature-optional block

		//

		public void change(async_optional p_async_optional, SyntaxTreeToken p_token, explicit_anonymous_function_signature_optional p_explicit_anonymous_function_signature_optional, block p_block)
		{
			_init ();
			this.kind = (uint) production_kind.g_anonymous_method_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_async_optional = p_async_optional;
			children [1] = m_delegate = p_token;
			children [2] = m_explicit_anonymous_function_signature_optional = p_explicit_anonymous_function_signature_optional;
			children [3] = m_block = p_block;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule anonymous-method-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_async_optional != null) && m_async_optional.checkInclusion (element) ||
				(m_delegate != null) && m_delegate.checkInclusion (element) ||
				(m_explicit_anonymous_function_signature_optional != null) && m_explicit_anonymous_function_signature_optional.checkInclusion (element) ||
				(m_block != null) && m_block.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule anonymous-method-expression

		//
		// emit production tree node associated with any production of syntax rule anonymous-method-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_anonymous_method_expression_1:
					// emit syntax tree node associated with production
					// anonymous-method-expression: async-optional delegate explicit-anonymous-function-signature-optional block

					s += m_async_optional.Emit (depth - 1);
					s += " ";
					s += m_delegate.Emit (depth - 1);
					s += " ";
					s += m_explicit_anonymous_function_signature_optional.Emit (depth - 1);
					s += " ";
					s += m_block.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule anonymous-method-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "anonymous_method_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_anonymous_method_expression_1:
					// emit syntax tree node associated with production
					// anonymous-method-expression: async-optional delegate explicit-anonymous-function-signature-optional block

					s += m_async_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "delegate";
					s += ' ';
					s += m_explicit_anonymous_function_signature_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_block.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule anonymous-method-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-method-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			anonymous_method_expression.production_kind kind = (anonymous_method_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case anonymous_method_expression.production_kind.g_anonymous_method_expression_1:
					// traverse syntax tree node associated with production
					// anonymous-method-expression: async-optional delegate explicit-anonymous-function-signature-optional block

						m_async_optional.Visit (visitor, appData);
						m_delegate.Visit (visitor, appData);
						m_explicit_anonymous_function_signature_optional.Visit (visitor, appData);
						m_block.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_async_optional?.reparent (this);
			m_delegate?.reparent (this);
			m_explicit_anonymous_function_signature_optional?.reparent (this);
			m_block?.reparent (this);
		}

		//
		// initialize object associated with syntax rule anonymous-method-expression
		//

		public void _init ()
		{
			m_async_optional = null;
			m_delegate = null;
			m_explicit_anonymous_function_signature_optional = null;
			m_block = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule anonymous-method-expression

		// counter of all nodes associated with syntax rule anonymous-method-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule anonymous-method-expression
		[DataMember (Name = "m_async_optional")] public async_optional m_async_optional { get; private set; }
		[DataMember (Name = "m_delegate")] public SyntaxTreeToken m_delegate { get; private set; }
		[DataMember (Name = "m_explicit_anonymous_function_signature_optional")] public explicit_anonymous_function_signature_optional m_explicit_anonymous_function_signature_optional { get; private set; }
		[DataMember (Name = "m_block")] public block m_block { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule anonymous-method-expression

		// delegate function (callback) prototype associated with syntax rule anonymous-method-expression
		public delegate bool anonymous_method_expression_Callback (SyntaxTreeCallbackReason reason, anonymous_method_expression.production_kind kind, anonymous_method_expression p_anonymous_method_expression);

		// event associated with syntax rule anonymous-method-expression
		public event anonymous_method_expression_Callback anonymous_method_expression_Event;

		// event trigger associated with syntax rule anonymous-method-expression
		public bool Raise_anonymous_method_expression_Event (SyntaxTreeCallbackReason reason, anonymous_method_expression.production_kind kind, anonymous_method_expression p_anonymous_method_expression)
		{
			bool? status = anonymous_method_expression_Event?.Invoke (reason, kind, p_anonymous_method_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule anonymous-method-expression
		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-method-expression
		//

		public void Traverse (anonymous_method_expression p_anonymous_method_expression)
		{
			if (p_anonymous_method_expression.isLocked())
				return;
			p_anonymous_method_expression.dolock();
			anonymous_method_expression.production_kind kind = (anonymous_method_expression.production_kind) p_anonymous_method_expression.kind;
			p_anonymous_method_expression.turn_reset ();
			if (Raise_anonymous_method_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_anonymous_method_expression))
			switch (kind)
			{
				case anonymous_method_expression.production_kind.g_anonymous_method_expression_1:
					// traverse syntax tree node associated with production
					// anonymous-method-expression: async-optional delegate explicit-anonymous-function-signature-optional block

					if (Raise_anonymous_method_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_method_expression))
						Traverse (p_anonymous_method_expression.m_async_optional);
					p_anonymous_method_expression.turn_inc ();
					if (Raise_anonymous_method_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_method_expression))
						Traverse (p_anonymous_method_expression.m_explicit_anonymous_function_signature_optional);
					p_anonymous_method_expression.turn_inc ();
					if (Raise_anonymous_method_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_method_expression))
						Traverse (p_anonymous_method_expression.m_block);
					p_anonymous_method_expression.turn_inc ();
					Raise_anonymous_method_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_method_expression);
				break;
			}
			Raise_anonymous_method_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_anonymous_method_expression);
			p_anonymous_method_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-method-expression
		//

		public void TraverseCommon (anonymous_method_expression p_anonymous_method_expression)
		{
			anonymous_method_expression.production_kind kind = (anonymous_method_expression.production_kind) p_anonymous_method_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_anonymous_method_expression))
			switch (kind)
			{
				case anonymous_method_expression.production_kind.g_anonymous_method_expression_1:
					// traverse syntax tree node associated with production
					// anonymous-method-expression: async-optional delegate explicit-anonymous-function-signature-optional block

						TraverseCommon (p_anonymous_method_expression.m_async_optional);
						TraverseCommon (p_anonymous_method_expression.m_delegate);
						TraverseCommon (p_anonymous_method_expression.m_explicit_anonymous_function_signature_optional);
						TraverseCommon (p_anonymous_method_expression.m_block);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_anonymous_method_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule anonymous-method-expression

		//
		// create syntax tree node associated with production
		// anonymous-method-expression: async-optional delegate explicit-anonymous-function-signature-optional block

		//

		public anonymous_method_expression anonymous_method_expression_1 (async_optional p_async_optional, SyntaxTreeToken p_token, explicit_anonymous_function_signature_optional p_explicit_anonymous_function_signature_optional, block p_block)
		{
			anonymous_method_expression p_anonymous_method_expression_ref = new anonymous_method_expression(p_async_optional, p_token, p_explicit_anonymous_function_signature_optional, p_block);
			p_async_optional.parent = p_anonymous_method_expression_ref;
			p_token.parent = p_anonymous_method_expression_ref;
			p_explicit_anonymous_function_signature_optional.parent = p_anonymous_method_expression_ref;
			p_block.parent = p_anonymous_method_expression_ref;
			Raise_anonymous_method_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_method_expression.production_kind.g_anonymous_method_expression_1, p_anonymous_method_expression_ref);
			return p_anonymous_method_expression_ref;
		}
		#endregion
	};
}
