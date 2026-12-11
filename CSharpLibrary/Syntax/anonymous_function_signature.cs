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
	// class associated with syntax rule anonymous-function-signature
	//

	[DataContract]
	public class	anonymous_function_signature : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule anonymous-function-signature
		public enum production_kind : ushort	// enumerated production(s) of syntax rule anonymous-function-signature
		{
			g_anonymous_function_signature_1 = 1,	// explicit-anonymous-function-signature

			g_anonymous_function_signature_2 = 2,	// implicit-anonymous-function-signature

		};
		#endregion
		#region production markers associated with the syntax rule anonymous-function-signature

		// markers associated with production: anonymous-function-signature -> explicit-anonymous-function-signature

		public enum production_marker_1 : ushort
		{
			m_explicit_anonymous_function_signature,
			final
		};

		// markers associated with production: anonymous-function-signature -> implicit-anonymous-function-signature

		public enum production_marker_2 : ushort
		{
			m_implicit_anonymous_function_signature,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule anonymous-function-signature

		// Constructor declaration(s) associated with production(s) of syntax rule anonymous-function-signature

		//
		// Constructor associated with the following production(s)
		// anonymous-function-signature -> explicit-anonymous-function-signature

		//

		public anonymous_function_signature (explicit_anonymous_function_signature p_explicit_anonymous_function_signature) : base ((uint) ProductionID._anonymous_function_signature_ID, (uint) production_kind.g_anonymous_function_signature_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_explicit_anonymous_function_signature = p_explicit_anonymous_function_signature;
		}

		//
		// Constructor associated with the following production(s)
		// anonymous-function-signature -> implicit-anonymous-function-signature

		//

		public anonymous_function_signature (implicit_anonymous_function_signature p_implicit_anonymous_function_signature) : base ((uint) ProductionID._anonymous_function_signature_ID, (uint) production_kind.g_anonymous_function_signature_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_implicit_anonymous_function_signature = p_implicit_anonymous_function_signature;
		}

		public anonymous_function_signature () { }

		// Copy constructor

		public anonymous_function_signature (anonymous_function_signature p_anonymous_function_signature) : base (p_anonymous_function_signature.id, p_anonymous_function_signature.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_anonymous_function_signature.appInfo;
			switch ((production_kind) p_anonymous_function_signature.kind)
			{
				case production_kind.g_anonymous_function_signature_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_explicit_anonymous_function_signature = (p_anonymous_function_signature.m_explicit_anonymous_function_signature != null) ? new explicit_anonymous_function_signature (p_anonymous_function_signature.m_explicit_anonymous_function_signature) : null) != null) m_explicit_anonymous_function_signature.parent = this;
					break;
				case production_kind.g_anonymous_function_signature_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_implicit_anonymous_function_signature = (p_anonymous_function_signature.m_implicit_anonymous_function_signature != null) ? new implicit_anonymous_function_signature (p_anonymous_function_signature.m_implicit_anonymous_function_signature) : null) != null) m_implicit_anonymous_function_signature.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "anonymous_function_signature" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new anonymous_function_signature (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_explicit_anonymous_function_signature?.Dispose ();
			m_implicit_anonymous_function_signature?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule anonymous-function-signature

		// Content changing function(s) associated with production(s) of syntax rule anonymous-function-signature

		//
		// Content changing function associated with following production(s)
		// anonymous-function-signature -> explicit-anonymous-function-signature

		//

		public void change(explicit_anonymous_function_signature p_explicit_anonymous_function_signature)
		{
			_init ();
			this.kind = (uint) production_kind.g_anonymous_function_signature_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_explicit_anonymous_function_signature = p_explicit_anonymous_function_signature;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// anonymous-function-signature -> implicit-anonymous-function-signature

		//

		public void change(implicit_anonymous_function_signature p_implicit_anonymous_function_signature)
		{
			_init ();
			this.kind = (uint) production_kind.g_anonymous_function_signature_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_implicit_anonymous_function_signature = p_implicit_anonymous_function_signature;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule anonymous-function-signature
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_explicit_anonymous_function_signature != null) && m_explicit_anonymous_function_signature.checkInclusion (element) ||
				(m_implicit_anonymous_function_signature != null) && m_implicit_anonymous_function_signature.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule anonymous-function-signature

		//
		// emit production tree node associated with any production of syntax rule anonymous-function-signature
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_anonymous_function_signature_1:
					// emit syntax tree node associated with production
					// anonymous-function-signature: explicit-anonymous-function-signature

					s += m_explicit_anonymous_function_signature.Emit (depth - 1);
				break;
				case production_kind.g_anonymous_function_signature_2:
					// emit syntax tree node associated with production
					// anonymous-function-signature: implicit-anonymous-function-signature

					s += m_implicit_anonymous_function_signature.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule anonymous-function-signature
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "anonymous_function_signature (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_anonymous_function_signature_1:
					// emit syntax tree node associated with production
					// anonymous-function-signature: explicit-anonymous-function-signature

					s += m_explicit_anonymous_function_signature.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_anonymous_function_signature_2:
					// emit syntax tree node associated with production
					// anonymous-function-signature: implicit-anonymous-function-signature

					s += m_implicit_anonymous_function_signature.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule anonymous-function-signature

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-signature with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			anonymous_function_signature.production_kind kind = (anonymous_function_signature.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case anonymous_function_signature.production_kind.g_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// anonymous-function-signature: explicit-anonymous-function-signature

						m_explicit_anonymous_function_signature.Visit (visitor, appData);
				break;
				case anonymous_function_signature.production_kind.g_anonymous_function_signature_2:
					// traverse syntax tree node associated with production
					// anonymous-function-signature: implicit-anonymous-function-signature

						m_implicit_anonymous_function_signature.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_explicit_anonymous_function_signature?.reparent (this);
			m_implicit_anonymous_function_signature?.reparent (this);
		}

		//
		// initialize object associated with syntax rule anonymous-function-signature
		//

		public void _init ()
		{
			m_explicit_anonymous_function_signature = null;
			m_implicit_anonymous_function_signature = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule anonymous-function-signature

		// counter of all nodes associated with syntax rule anonymous-function-signature
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule anonymous-function-signature
		[DataMember (Name = "m_explicit_anonymous_function_signature")] public explicit_anonymous_function_signature m_explicit_anonymous_function_signature { get; private set; }
		[DataMember (Name = "m_implicit_anonymous_function_signature")] public implicit_anonymous_function_signature m_implicit_anonymous_function_signature { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule anonymous-function-signature

		// delegate function (callback) prototype associated with syntax rule anonymous-function-signature
		public delegate bool anonymous_function_signature_Callback (SyntaxTreeCallbackReason reason, anonymous_function_signature.production_kind kind, anonymous_function_signature p_anonymous_function_signature);

		// event associated with syntax rule anonymous-function-signature
		public event anonymous_function_signature_Callback anonymous_function_signature_Event;

		// event trigger associated with syntax rule anonymous-function-signature
		public bool Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason reason, anonymous_function_signature.production_kind kind, anonymous_function_signature p_anonymous_function_signature)
		{
			bool? status = anonymous_function_signature_Event?.Invoke (reason, kind, p_anonymous_function_signature);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule anonymous-function-signature
		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-signature
		//

		public void Traverse (anonymous_function_signature p_anonymous_function_signature)
		{
			if (p_anonymous_function_signature.isLocked())
				return;
			p_anonymous_function_signature.dolock();
			anonymous_function_signature.production_kind kind = (anonymous_function_signature.production_kind) p_anonymous_function_signature.kind;
			p_anonymous_function_signature.turn_reset ();
			if (Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_anonymous_function_signature))
			switch (kind)
			{
				case anonymous_function_signature.production_kind.g_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// anonymous-function-signature: explicit-anonymous-function-signature

					if (Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_signature))
						Traverse (p_anonymous_function_signature.m_explicit_anonymous_function_signature);
					p_anonymous_function_signature.turn_inc ();
					Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_signature);
				break;
				case anonymous_function_signature.production_kind.g_anonymous_function_signature_2:
					// traverse syntax tree node associated with production
					// anonymous-function-signature: implicit-anonymous-function-signature

					if (Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_signature))
						Traverse (p_anonymous_function_signature.m_implicit_anonymous_function_signature);
					p_anonymous_function_signature.turn_inc ();
					Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_anonymous_function_signature);
				break;
			}
			Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_anonymous_function_signature);
			p_anonymous_function_signature.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule anonymous-function-signature
		//

		public void TraverseCommon (anonymous_function_signature p_anonymous_function_signature)
		{
			anonymous_function_signature.production_kind kind = (anonymous_function_signature.production_kind) p_anonymous_function_signature.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_anonymous_function_signature))
			switch (kind)
			{
				case anonymous_function_signature.production_kind.g_anonymous_function_signature_1:
					// traverse syntax tree node associated with production
					// anonymous-function-signature: explicit-anonymous-function-signature

						TraverseCommon (p_anonymous_function_signature.m_explicit_anonymous_function_signature);
				break;
				case anonymous_function_signature.production_kind.g_anonymous_function_signature_2:
					// traverse syntax tree node associated with production
					// anonymous-function-signature: implicit-anonymous-function-signature

						TraverseCommon (p_anonymous_function_signature.m_implicit_anonymous_function_signature);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_anonymous_function_signature);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule anonymous-function-signature

		//
		// create syntax tree node associated with production
		// anonymous-function-signature: explicit-anonymous-function-signature

		//

		public anonymous_function_signature anonymous_function_signature_1 (explicit_anonymous_function_signature p_explicit_anonymous_function_signature)
		{
			anonymous_function_signature p_anonymous_function_signature_ref = new anonymous_function_signature(p_explicit_anonymous_function_signature);
			p_explicit_anonymous_function_signature.parent = p_anonymous_function_signature_ref;
			Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_signature.production_kind.g_anonymous_function_signature_1, p_anonymous_function_signature_ref);
			return p_anonymous_function_signature_ref;
		}

		//
		// create syntax tree node associated with production
		// anonymous-function-signature: implicit-anonymous-function-signature

		//

		public anonymous_function_signature anonymous_function_signature_2 (implicit_anonymous_function_signature p_implicit_anonymous_function_signature)
		{
			anonymous_function_signature p_anonymous_function_signature_ref = new anonymous_function_signature(p_implicit_anonymous_function_signature);
			p_implicit_anonymous_function_signature.parent = p_anonymous_function_signature_ref;
			Raise_anonymous_function_signature_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, anonymous_function_signature.production_kind.g_anonymous_function_signature_2, p_anonymous_function_signature_ref);
			return p_anonymous_function_signature_ref;
		}
		#endregion
	};
}
