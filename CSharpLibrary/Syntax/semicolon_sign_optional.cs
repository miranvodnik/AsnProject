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
	// class associated with syntax rule semicolon-sign-optional
	//

	[DataContract]
	public class	semicolon_sign_optional : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule semicolon-sign-optional
		public enum production_kind : ushort	// enumerated production(s) of syntax rule semicolon-sign-optional
		{
			g_semicolon_sign_optional_1 = 1,	// %empty

			g_semicolon_sign_optional_2 = 2,	// semicolon-sign

		};
		#endregion
		#region production markers associated with the syntax rule semicolon-sign-optional

		// markers associated with production: semicolon-sign-optional -> %empty

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: semicolon-sign-optional -> semicolon-sign

		public enum production_marker_2 : ushort
		{
			m_semicolon_sign,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule semicolon-sign-optional

		// Constructor declaration(s) associated with production(s) of syntax rule semicolon-sign-optional

		//
		// Constructor associated with the following production(s)
		// semicolon-sign-optional -> %empty

		//

		public semicolon_sign_optional () : base ((uint) ProductionID._semicolon_sign_optional_ID, (uint) production_kind.g_semicolon_sign_optional_1)
		{
			++g_counter;
			_init ();
			children = Array.Empty <SyntaxTreeBase> ();
		}

		//
		// Constructor associated with the following production(s)
		// semicolon-sign-optional -> semicolon-sign

		//

		public semicolon_sign_optional (semicolon_sign p_semicolon_sign) : base ((uint) ProductionID._semicolon_sign_optional_ID, (uint) production_kind.g_semicolon_sign_optional_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_semicolon_sign = p_semicolon_sign;
		}

		// Copy constructor

		public semicolon_sign_optional (semicolon_sign_optional p_semicolon_sign_optional) : base (p_semicolon_sign_optional.id, p_semicolon_sign_optional.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_semicolon_sign_optional.appInfo;
			switch ((production_kind) p_semicolon_sign_optional.kind)
			{
				case production_kind.g_semicolon_sign_optional_1:
					children = Array.Empty <SyntaxTreeBase> ();
					break;
				case production_kind.g_semicolon_sign_optional_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_semicolon_sign = (p_semicolon_sign_optional.m_semicolon_sign != null) ? new semicolon_sign (p_semicolon_sign_optional.m_semicolon_sign) : null) != null) m_semicolon_sign.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "semicolon_sign_optional" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new semicolon_sign_optional (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_semicolon_sign?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule semicolon-sign-optional

		// Content changing function(s) associated with production(s) of syntax rule semicolon-sign-optional

		//
		// Content changing function associated with following production(s)
		// semicolon-sign-optional -> %empty

		//

		public void change()
		{
			_init ();
			this.kind = (uint) production_kind.g_semicolon_sign_optional_1;
			children = Array.Empty <SyntaxTreeBase> ();
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// semicolon-sign-optional -> semicolon-sign

		//

		public void change(semicolon_sign p_semicolon_sign)
		{
			_init ();
			this.kind = (uint) production_kind.g_semicolon_sign_optional_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_semicolon_sign = p_semicolon_sign;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule semicolon-sign-optional
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_semicolon_sign != null) && m_semicolon_sign.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule semicolon-sign-optional

		//
		// emit production tree node associated with any production of syntax rule semicolon-sign-optional
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_semicolon_sign_optional_1:
					// emit syntax tree node associated with production
					// semicolon-sign-optional: %empty

				break;
				case production_kind.g_semicolon_sign_optional_2:
					// emit syntax tree node associated with production
					// semicolon-sign-optional: semicolon-sign

					s += m_semicolon_sign.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule semicolon-sign-optional
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "semicolon_sign_optional (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_semicolon_sign_optional_1:
					// emit syntax tree node associated with production
					// semicolon-sign-optional: %empty

				break;
				case production_kind.g_semicolon_sign_optional_2:
					// emit syntax tree node associated with production
					// semicolon-sign-optional: semicolon-sign

					s += m_semicolon_sign.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule semicolon-sign-optional

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule semicolon-sign-optional with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			semicolon_sign_optional.production_kind kind = (semicolon_sign_optional.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case semicolon_sign_optional.production_kind.g_semicolon_sign_optional_1:
					// traverse syntax tree node associated with production
					// semicolon-sign-optional: %empty

				break;
				case semicolon_sign_optional.production_kind.g_semicolon_sign_optional_2:
					// traverse syntax tree node associated with production
					// semicolon-sign-optional: semicolon-sign

						m_semicolon_sign.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_semicolon_sign?.reparent (this);
		}

		//
		// initialize object associated with syntax rule semicolon-sign-optional
		//

		public void _init ()
		{
			m_semicolon_sign = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule semicolon-sign-optional

		// counter of all nodes associated with syntax rule semicolon-sign-optional
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule semicolon-sign-optional
		[DataMember (Name = "m_semicolon_sign")] public semicolon_sign m_semicolon_sign { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule semicolon-sign-optional

		// delegate function (callback) prototype associated with syntax rule semicolon-sign-optional
		public delegate bool semicolon_sign_optional_Callback (SyntaxTreeCallbackReason reason, semicolon_sign_optional.production_kind kind, semicolon_sign_optional p_semicolon_sign_optional);

		// event associated with syntax rule semicolon-sign-optional
		public event semicolon_sign_optional_Callback semicolon_sign_optional_Event;

		// event trigger associated with syntax rule semicolon-sign-optional
		public bool Raise_semicolon_sign_optional_Event (SyntaxTreeCallbackReason reason, semicolon_sign_optional.production_kind kind, semicolon_sign_optional p_semicolon_sign_optional)
		{
			bool? status = semicolon_sign_optional_Event?.Invoke (reason, kind, p_semicolon_sign_optional);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule semicolon-sign-optional
		//
		// traverse syntax tree node associated with any production of syntax rule semicolon-sign-optional
		//

		public void Traverse (semicolon_sign_optional p_semicolon_sign_optional)
		{
			if (p_semicolon_sign_optional.isLocked())
				return;
			p_semicolon_sign_optional.dolock();
			semicolon_sign_optional.production_kind kind = (semicolon_sign_optional.production_kind) p_semicolon_sign_optional.kind;
			p_semicolon_sign_optional.turn_reset ();
			if (Raise_semicolon_sign_optional_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_semicolon_sign_optional))
			switch (kind)
			{
				case semicolon_sign_optional.production_kind.g_semicolon_sign_optional_1:
					// traverse syntax tree node associated with production
					// semicolon-sign-optional: %empty

				break;
				case semicolon_sign_optional.production_kind.g_semicolon_sign_optional_2:
					// traverse syntax tree node associated with production
					// semicolon-sign-optional: semicolon-sign

					if (Raise_semicolon_sign_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_semicolon_sign_optional))
						Traverse (p_semicolon_sign_optional.m_semicolon_sign);
					p_semicolon_sign_optional.turn_inc ();
					Raise_semicolon_sign_optional_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_semicolon_sign_optional);
				break;
			}
			Raise_semicolon_sign_optional_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_semicolon_sign_optional);
			p_semicolon_sign_optional.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule semicolon-sign-optional
		//

		public void TraverseCommon (semicolon_sign_optional p_semicolon_sign_optional)
		{
			semicolon_sign_optional.production_kind kind = (semicolon_sign_optional.production_kind) p_semicolon_sign_optional.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_semicolon_sign_optional))
			switch (kind)
			{
				case semicolon_sign_optional.production_kind.g_semicolon_sign_optional_1:
					// traverse syntax tree node associated with production
					// semicolon-sign-optional: %empty

				break;
				case semicolon_sign_optional.production_kind.g_semicolon_sign_optional_2:
					// traverse syntax tree node associated with production
					// semicolon-sign-optional: semicolon-sign

						TraverseCommon (p_semicolon_sign_optional.m_semicolon_sign);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_semicolon_sign_optional);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule semicolon-sign-optional

		//
		// create syntax tree node associated with production
		// semicolon-sign-optional: %empty

		//

		public semicolon_sign_optional semicolon_sign_optional_1 ()
		{
			semicolon_sign_optional p_semicolon_sign_optional_ref = new semicolon_sign_optional();
			Raise_semicolon_sign_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, semicolon_sign_optional.production_kind.g_semicolon_sign_optional_1, p_semicolon_sign_optional_ref);
			return p_semicolon_sign_optional_ref;
		}

		//
		// create syntax tree node associated with production
		// semicolon-sign-optional: semicolon-sign

		//

		public semicolon_sign_optional semicolon_sign_optional_2 (semicolon_sign p_semicolon_sign)
		{
			semicolon_sign_optional p_semicolon_sign_optional_ref = new semicolon_sign_optional(p_semicolon_sign);
			p_semicolon_sign.parent = p_semicolon_sign_optional_ref;
			Raise_semicolon_sign_optional_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, semicolon_sign_optional.production_kind.g_semicolon_sign_optional_2, p_semicolon_sign_optional_ref);
			return p_semicolon_sign_optional_ref;
		}
		#endregion
	};
}
