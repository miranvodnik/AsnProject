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
	// class associated with syntax rule implicit-anonymous-function-signature
	//

	[DataContract]
	public class	implicit_anonymous_function_signature : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule implicit-anonymous-function-signature
		public enum production_kind : ushort	// enumerated production(s) of syntax rule implicit-anonymous-function-signature
		{
			g_implicit_anonymous_function_signature_1 = 1,	// '(' implicit-anonymous-function-parameter-list-optional ')'

			g_implicit_anonymous_function_signature_2 = 2,	// implicit-anonymous-function-parameter

		};
		#endregion
		#region production markers associated with the syntax rule implicit-anonymous-function-signature

		// markers associated with production: implicit-anonymous-function-signature -> '(' implicit-anonymous-function-parameter-list-optional ')'

		public enum production_marker_1 : ushort
		{
			m_implicit_anonymous_function_parameter_list_optional,
			final
		};

		// markers associated with production: implicit-anonymous-function-signature -> implicit-anonymous-function-parameter

		public enum production_marker_2 : ushort
		{
			m_implicit_anonymous_function_parameter,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule implicit-anonymous-function-signature

		// Constructor declaration(s) associated with production(s) of syntax rule implicit-anonymous-function-signature

		//
		// Constructor associated with the following production(s)
		// implicit-anonymous-function-signature -> '(' implicit-anonymous-function-parameter-list-optional ')'

		//

		public implicit_anonymous_function_signature (SyntaxTreeToken p_token, implicit_anonymous_function_parameter_list_optional p_implicit_anonymous_function_parameter_list_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._implicit_anonymous_function_signature_ID, (uint) production_kind.g_implicit_anonymous_function_signature_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_lrb = p_token;
			children[1] = m_implicit_anonymous_function_parameter_list_optional = p_implicit_anonymous_function_parameter_list_optional;
			children[2] = m_rrb = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// implicit-anonymous-function-signature -> implicit-anonymous-function-parameter

		//

		public implicit_anonymous_function_signature (implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter) : base ((uint) ProductionID._implicit_anonymous_function_signature_ID, (uint) production_kind.g_implicit_anonymous_function_signature_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_implicit_anonymous_function_parameter = p_implicit_anonymous_function_parameter;
		}

		public implicit_anonymous_function_signature () { }

		// Copy constructor

		public implicit_anonymous_function_signature (implicit_anonymous_function_signature p_implicit_anonymous_function_signature) : base (p_implicit_anonymous_function_signature.id, p_implicit_anonymous_function_signature.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_implicit_anonymous_function_signature.appInfo;
			switch ((production_kind) p_implicit_anonymous_function_signature.kind)
			{
				case production_kind.g_implicit_anonymous_function_signature_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_lrb = (p_implicit_anonymous_function_signature.m_lrb != null) ? new SyntaxTreeToken (p_implicit_anonymous_function_signature.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [1] = m_implicit_anonymous_function_parameter_list_optional = (p_implicit_anonymous_function_signature.m_implicit_anonymous_function_parameter_list_optional != null) ? new implicit_anonymous_function_parameter_list_optional (p_implicit_anonymous_function_signature.m_implicit_anonymous_function_parameter_list_optional) : null) != null) m_implicit_anonymous_function_parameter_list_optional.parent = this;
					if ((children [2] = m_rrb = (p_implicit_anonymous_function_signature.m_rrb != null) ? new SyntaxTreeToken (p_implicit_anonymous_function_signature.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_implicit_anonymous_function_signature_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_implicit_anonymous_function_parameter = (p_implicit_anonymous_function_signature.m_implicit_anonymous_function_parameter != null) ? new implicit_anonymous_function_parameter (p_implicit_anonymous_function_signature.m_implicit_anonymous_function_parameter) : null) != null) m_implicit_anonymous_function_parameter.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "implicit_anonymous_function_signature" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new implicit_anonymous_function_signature (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_lrb?.Dispose ();
			m_implicit_anonymous_function_parameter_list_optional?.Dispose ();
			m_rrb?.Dispose ();
			m_implicit_anonymous_function_parameter?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule implicit-anonymous-function-signature

		// Content changing function(s) associated with production(s) of syntax rule implicit-anonymous-function-signature

		//
		// Content changing function associated with following production(s)
		// implicit-anonymous-function-signature -> '(' implicit-anonymous-function-parameter-list-optional ')'

		//

		public void change(SyntaxTreeToken p_token, implicit_anonymous_function_parameter_list_optional p_implicit_anonymous_function_parameter_list_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_implicit_anonymous_function_signature_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_lrb = p_token;
			children [1] = m_implicit_anonymous_function_parameter_list_optional = p_implicit_anonymous_function_parameter_list_optional;
			children [2] = m_rrb = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// implicit-anonymous-function-signature -> implicit-anonymous-function-parameter

		//

		public void change(implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter)
		{
			_init ();
			this.kind = (uint) production_kind.g_implicit_anonymous_function_signature_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_implicit_anonymous_function_parameter = p_implicit_anonymous_function_parameter;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule implicit-anonymous-function-signature
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_implicit_anonymous_function_parameter_list_optional != null) && m_implicit_anonymous_function_parameter_list_optional.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_implicit_anonymous_function_parameter != null) && m_implicit_anonymous_function_parameter.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule implicit-anonymous-function-signature

		//
		// emit production tree node associated with any production of syntax rule implicit-anonymous-function-signature
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_implicit_anonymous_function_signature_1:
					// emit syntax tree node associated with production
					// implicit-anonymous-function-signature: '(' implicit-anonymous-function-parameter-list-optional ')'

					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_implicit_anonymous_function_parameter_list_optional.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_implicit_anonymous_function_signature_2:
					// emit syntax tree node associated with production
					// implicit-anonymous-function-signature: implicit-anonymous-function-parameter

					s += m_implicit_anonymous_function_parameter.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule implicit-anonymous-function-signature
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "implicit_anonymous_function_signature (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_implicit_anonymous_function_signature_1:
					// emit syntax tree node associated with production
					// implicit-anonymous-function-signature: '(' implicit-anonymous-function-parameter-list-optional ')'

					s += "lrb";
					s += ' ';
					s += m_implicit_anonymous_function_parameter_list_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_implicit_anonymous_function_signature_2:
					// emit syntax tree node associated with production
					// implicit-anonymous-function-signature: implicit-anonymous-function-parameter

					s += m_implicit_anonymous_function_parameter.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule implicit-anonymous-function-signature

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule implicit-anonymous-function-signature with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			implicit_anonymous_function_signature.production_kind kind = (implicit_anonymous_function_signature.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case implicit_anonymous_function_signature.production_kind.g_implicit_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-signature: '(' implicit-anonymous-function-parameter-list-optional ')'

						m_lrb.Visit (visitor, appData);
						m_implicit_anonymous_function_parameter_list_optional.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case implicit_anonymous_function_signature.production_kind.g_implicit_anonymous_function_signature_2:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-signature: implicit-anonymous-function-parameter

						m_implicit_anonymous_function_parameter.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_lrb?.reparent (this);
			m_implicit_anonymous_function_parameter_list_optional?.reparent (this);
			m_rrb?.reparent (this);
			m_implicit_anonymous_function_parameter?.reparent (this);
		}

		//
		// initialize object associated with syntax rule implicit-anonymous-function-signature
		//

		public void _init ()
		{
			m_lrb = null;
			m_implicit_anonymous_function_parameter_list_optional = null;
			m_rrb = null;
			m_implicit_anonymous_function_parameter = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule implicit-anonymous-function-signature

		// counter of all nodes associated with syntax rule implicit-anonymous-function-signature
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule implicit-anonymous-function-signature
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_implicit_anonymous_function_parameter_list_optional")] public implicit_anonymous_function_parameter_list_optional m_implicit_anonymous_function_parameter_list_optional { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_implicit_anonymous_function_parameter")] public implicit_anonymous_function_parameter m_implicit_anonymous_function_parameter { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule implicit-anonymous-function-signature

		// delegate function (callback) prototype associated with syntax rule implicit-anonymous-function-signature
		public delegate bool implicit_anonymous_function_signature_Callback (SyntaxTreeCallbackReason reason, implicit_anonymous_function_signature.production_kind kind, implicit_anonymous_function_signature p_implicit_anonymous_function_signature);

		// event associated with syntax rule implicit-anonymous-function-signature
		public event implicit_anonymous_function_signature_Callback implicit_anonymous_function_signature_Event;

		// event trigger associated with syntax rule implicit-anonymous-function-signature
		public bool Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason reason, implicit_anonymous_function_signature.production_kind kind, implicit_anonymous_function_signature p_implicit_anonymous_function_signature)
		{
			bool? status = implicit_anonymous_function_signature_Event?.Invoke (reason, kind, p_implicit_anonymous_function_signature);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule implicit-anonymous-function-signature
		//
		// traverse syntax tree node associated with any production of syntax rule implicit-anonymous-function-signature
		//

		public void Traverse (implicit_anonymous_function_signature p_implicit_anonymous_function_signature)
		{
			if (p_implicit_anonymous_function_signature.isLocked())
				return;
			p_implicit_anonymous_function_signature.dolock();
			implicit_anonymous_function_signature.production_kind kind = (implicit_anonymous_function_signature.production_kind) p_implicit_anonymous_function_signature.kind;
			p_implicit_anonymous_function_signature.turn_reset ();
			if (Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_implicit_anonymous_function_signature))
			switch (kind)
			{
				case implicit_anonymous_function_signature.production_kind.g_implicit_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-signature: '(' implicit-anonymous-function-parameter-list-optional ')'

					if (Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_implicit_anonymous_function_signature))
						Traverse (p_implicit_anonymous_function_signature.m_implicit_anonymous_function_parameter_list_optional);
					p_implicit_anonymous_function_signature.turn_inc ();
					Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_implicit_anonymous_function_signature);
				break;
				case implicit_anonymous_function_signature.production_kind.g_implicit_anonymous_function_signature_2:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-signature: implicit-anonymous-function-parameter

					if (Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_implicit_anonymous_function_signature))
						Traverse (p_implicit_anonymous_function_signature.m_implicit_anonymous_function_parameter);
					p_implicit_anonymous_function_signature.turn_inc ();
					Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_implicit_anonymous_function_signature);
				break;
			}
			Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_implicit_anonymous_function_signature);
			p_implicit_anonymous_function_signature.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule implicit-anonymous-function-signature
		//

		public void TraverseCommon (implicit_anonymous_function_signature p_implicit_anonymous_function_signature)
		{
			implicit_anonymous_function_signature.production_kind kind = (implicit_anonymous_function_signature.production_kind) p_implicit_anonymous_function_signature.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_implicit_anonymous_function_signature))
			switch (kind)
			{
				case implicit_anonymous_function_signature.production_kind.g_implicit_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-signature: '(' implicit-anonymous-function-parameter-list-optional ')'

						TraverseCommon (p_implicit_anonymous_function_signature.m_lrb);
						TraverseCommon (p_implicit_anonymous_function_signature.m_implicit_anonymous_function_parameter_list_optional);
						TraverseCommon (p_implicit_anonymous_function_signature.m_rrb);
				break;
				case implicit_anonymous_function_signature.production_kind.g_implicit_anonymous_function_signature_2:
					// traverse syntax tree node associated with production
					// implicit-anonymous-function-signature: implicit-anonymous-function-parameter

						TraverseCommon (p_implicit_anonymous_function_signature.m_implicit_anonymous_function_parameter);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_implicit_anonymous_function_signature);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule implicit-anonymous-function-signature

		//
		// create syntax tree node associated with production
		// implicit-anonymous-function-signature: '(' implicit-anonymous-function-parameter-list-optional ')'

		//

		public implicit_anonymous_function_signature implicit_anonymous_function_signature_1 (SyntaxTreeToken p_token, implicit_anonymous_function_parameter_list_optional p_implicit_anonymous_function_parameter_list_optional, SyntaxTreeToken p_token_1)
		{
			implicit_anonymous_function_signature p_implicit_anonymous_function_signature_ref = new implicit_anonymous_function_signature(p_token, p_implicit_anonymous_function_parameter_list_optional, p_token_1);
			p_token.parent = p_implicit_anonymous_function_signature_ref;
			p_implicit_anonymous_function_parameter_list_optional.parent = p_implicit_anonymous_function_signature_ref;
			p_token_1.parent = p_implicit_anonymous_function_signature_ref;
			Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, implicit_anonymous_function_signature.production_kind.g_implicit_anonymous_function_signature_1, p_implicit_anonymous_function_signature_ref);
			return p_implicit_anonymous_function_signature_ref;
		}

		//
		// create syntax tree node associated with production
		// implicit-anonymous-function-signature: implicit-anonymous-function-parameter

		//

		public implicit_anonymous_function_signature implicit_anonymous_function_signature_2 (implicit_anonymous_function_parameter p_implicit_anonymous_function_parameter)
		{
			implicit_anonymous_function_signature p_implicit_anonymous_function_signature_ref = new implicit_anonymous_function_signature(p_implicit_anonymous_function_parameter);
			p_implicit_anonymous_function_parameter.parent = p_implicit_anonymous_function_signature_ref;
			Raise_implicit_anonymous_function_signature_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, implicit_anonymous_function_signature.production_kind.g_implicit_anonymous_function_signature_2, p_implicit_anonymous_function_signature_ref);
			return p_implicit_anonymous_function_signature_ref;
		}
		#endregion
	};
}
