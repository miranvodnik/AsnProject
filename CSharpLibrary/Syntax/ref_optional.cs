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
	// class associated with syntax rule ref-optional
	//

	[DataContract]
	public class	ref_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule ref-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule ref-optional
		{
			g_ref_optional_1 = 1,	// %empty

			g_ref_optional_2 = 2,	// ref

		};
		#endregion
		#region production markers associated with the syntax rule ref-optional

		// markers associated with production: ref-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: ref-optional -> ref

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule ref-optional

		// Constructor declaration(s) associated with production(s) of syntax rule ref-optional

		//
		// Constructor associated with the following production(s)
		// ref-optional -> %empty

		//

		public ref_optional () : base ((uint) ProductionID._ref_optional_ID, (uint) production_kind.g_ref_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// ref-optional -> ref

		//

		public ref_optional (SyntaxTreeToken p_token) : base ((uint) ProductionID._ref_optional_ID, (uint) production_kind.g_ref_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_ref = p_token;
		}

		// Copy constructor

		public ref_optional (ref_optional p_ref_optional) : base (p_ref_optional.id, p_ref_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_ref_optional.appInfo;
			switch ((production_kind) p_ref_optional.kind)
			{
				case production_kind.g_ref_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_ref_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ref = (p_ref_optional.m_ref != null) ? new SyntaxTreeToken (p_ref_optional.m_ref) : null) != null) m_ref.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "ref_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new ref_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ref?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule ref-optional

		// Content changing function(s) associated with production(s) of syntax rule ref-optional

		//
		// Content changing function associated with following production(s)
		// ref-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_ref_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// ref-optional -> ref

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_ref_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_ref = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule ref-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule ref-optional

		//
		// emit production tree node associated with any production of syntax rule ref-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_ref_optional_1:
					// emit syntax tree node associated with production
					// ref-optional: %empty

				break;
				case production_kind.g_ref_optional_2:
					// emit syntax tree node associated with production
					// ref-optional: ref

					s += m_ref.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule ref-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "ref_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_ref_optional_1:
					// emit syntax tree node associated with production
					// ref-optional: %empty

				break;
				case production_kind.g_ref_optional_2:
					// emit syntax tree node associated with production
					// ref-optional: ref

					s += "ref";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule ref-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule ref-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			ref_optional.production_kind kind = (ref_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case ref_optional.production_kind.g_ref_optional_1:
					// traverse syntax tree node associated with production
					// ref-optional: %empty

				break;
				case ref_optional.production_kind.g_ref_optional_2:
					// traverse syntax tree node associated with production
					// ref-optional: ref

						m_ref.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ref?.reparent (this);
		}

		//
		// initialize object associated with syntax rule ref-optional
		//

		public void _init ()
		{
			m_ref = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule ref-optional

		// counter of all nodes associated with syntax rule ref-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule ref-optional
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule ref-optional

		// delegate function (callback) prototype associated with syntax rule ref-optional
		public delegate bool ref_optional_Callback (SyntaxTreeCallbackReason reason, ref_optional.production_kind kind, ref_optional p_ref_optional);

		// event associated with syntax rule ref-optional
		public event ref_optional_Callback ref_optional_Event;

		// event trigger associated with syntax rule ref-optional
		public bool Raise_ref_optional_Event (SyntaxTreeCallbackReason reason, ref_optional.production_kind kind, ref_optional p_ref_optional)
		{
			bool? status = ref_optional_Event?.Invoke (reason, kind, p_ref_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule ref-optional
		//
		// traverse syntax tree node associated with any production of syntax rule ref-optional
		//

		public void Traverse (ref_optional p_ref_optional)
		{
			if (p_ref_optional.isLocked())
				return;
			p_ref_optional.dolock();
			ref_optional.production_kind kind = (ref_optional.production_kind) p_ref_optional.kind;
			p_ref_optional.turn_reset ();
			if (Raise_ref_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_ref_optional))
			switch (kind)
			{
				case ref_optional.production_kind.g_ref_optional_1:
					// traverse syntax tree node associated with production
					// ref-optional: %empty

				break;
				case ref_optional.production_kind.g_ref_optional_2:
					// traverse syntax tree node associated with production
					// ref-optional: ref

				break;
			}
			Raise_ref_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_ref_optional);
			p_ref_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule ref-optional
		//

		public void TraverseCommon (ref_optional p_ref_optional)
		{
			ref_optional.production_kind kind = (ref_optional.production_kind) p_ref_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_ref_optional))
			switch (kind)
			{
				case ref_optional.production_kind.g_ref_optional_1:
					// traverse syntax tree node associated with production
					// ref-optional: %empty

				break;
				case ref_optional.production_kind.g_ref_optional_2:
					// traverse syntax tree node associated with production
					// ref-optional: ref

						TraverseCommon (p_ref_optional.m_ref);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_ref_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule ref-optional

		//
		// create syntax tree node associated with production
		// ref-optional: %empty

		//

		public ref_optional ref_optional_1 ()
		{
			ref_optional p_ref_optional_ref = new ref_optional();
			Raise_ref_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ref_optional.production_kind.g_ref_optional_1, p_ref_optional_ref);
			return p_ref_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// ref-optional: ref

		//

		public ref_optional ref_optional_2 (SyntaxTreeToken p_token)
		{
			ref_optional p_ref_optional_ref = new ref_optional(p_token);
			p_token.parent = p_ref_optional_ref;
			Raise_ref_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ref_optional.production_kind.g_ref_optional_2, p_ref_optional_ref);
			return p_ref_optional_ref;
		}
		#endregion
	};
}
