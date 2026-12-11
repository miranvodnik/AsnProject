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
	// class associated with syntax rule enum-modifier
	//

	[DataContract]
	public class	enum_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule enum-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule enum-modifier
		{
			g_enum_modifier_1 = 1,	// new

			g_enum_modifier_2 = 2,	// public

			g_enum_modifier_3 = 3,	// protected

			g_enum_modifier_4 = 4,	// internal

			g_enum_modifier_5 = 5,	// private

		};
		#endregion
		#region production markers associated with the syntax rule enum-modifier

		// markers associated with production: enum-modifier -> new

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: enum-modifier -> public

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: enum-modifier -> protected

		public enum production_marker_3 : ushort
		{
			final
		};

		// markers associated with production: enum-modifier -> internal

		public enum production_marker_4 : ushort
		{
			final
		};

		// markers associated with production: enum-modifier -> private

		public enum production_marker_5 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule enum-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule enum-modifier

		//
		// Constructor associated with the following production(s)
		// enum-modifier -> new

		// enum-modifier -> public

		// enum-modifier -> protected

		// enum-modifier -> internal

		// enum-modifier -> private

		//

		public enum_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._enum_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_enum_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_new = p_token;
				break;
			case production_kind.g_enum_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_public = p_token;
				break;
			case production_kind.g_enum_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_protected = p_token;
				break;
			case production_kind.g_enum_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_internal = p_token;
				break;
			case production_kind.g_enum_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_private = p_token;
				break;
			default:
				{
					string[] args = new string[] { "enum_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public enum_modifier () { }

		// Copy constructor

		public enum_modifier (enum_modifier p_enum_modifier) : base (p_enum_modifier.id, p_enum_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_enum_modifier.appInfo;
			switch ((production_kind) p_enum_modifier.kind)
			{
				case production_kind.g_enum_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_new = (p_enum_modifier.m_new != null) ? new SyntaxTreeToken (p_enum_modifier.m_new) : null) != null) m_new.parent = this;
					break;
				case production_kind.g_enum_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_public = (p_enum_modifier.m_public != null) ? new SyntaxTreeToken (p_enum_modifier.m_public) : null) != null) m_public.parent = this;
					break;
				case production_kind.g_enum_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_protected = (p_enum_modifier.m_protected != null) ? new SyntaxTreeToken (p_enum_modifier.m_protected) : null) != null) m_protected.parent = this;
					break;
				case production_kind.g_enum_modifier_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_internal = (p_enum_modifier.m_internal != null) ? new SyntaxTreeToken (p_enum_modifier.m_internal) : null) != null) m_internal.parent = this;
					break;
				case production_kind.g_enum_modifier_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_private = (p_enum_modifier.m_private != null) ? new SyntaxTreeToken (p_enum_modifier.m_private) : null) != null) m_private.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "enum_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new enum_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_new?.Dispose ();
			m_public?.Dispose ();
			m_protected?.Dispose ();
			m_internal?.Dispose ();
			m_private?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule enum-modifier

		// Content changing function(s) associated with production(s) of syntax rule enum-modifier

		//
		// Content changing function associated with following production(s)
		// enum-modifier -> new

		// enum-modifier -> public

		// enum-modifier -> protected

		// enum-modifier -> internal

		// enum-modifier -> private

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_enum_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_new = p_token;
				break;
			case production_kind.g_enum_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_public = p_token;
				break;
			case production_kind.g_enum_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_protected = p_token;
				break;
			case production_kind.g_enum_modifier_4:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_internal = p_token;
				break;
			case production_kind.g_enum_modifier_5:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_private = p_token;
				break;
			default:
				{
					string[] args = new string[] { "enum_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule enum-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_new != null) && m_new.checkInclusion (element) ||
				(m_public != null) && m_public.checkInclusion (element) ||
				(m_protected != null) && m_protected.checkInclusion (element) ||
				(m_internal != null) && m_internal.checkInclusion (element) ||
				(m_private != null) && m_private.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule enum-modifier

		//
		// emit production tree node associated with any production of syntax rule enum-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_enum_modifier_1:
					// emit syntax tree node associated with production
					// enum-modifier: new

					s += m_new.Emit (depth - 1);
				break;
				case production_kind.g_enum_modifier_2:
					// emit syntax tree node associated with production
					// enum-modifier: public

					s += m_public.Emit (depth - 1);
				break;
				case production_kind.g_enum_modifier_3:
					// emit syntax tree node associated with production
					// enum-modifier: protected

					s += m_protected.Emit (depth - 1);
				break;
				case production_kind.g_enum_modifier_4:
					// emit syntax tree node associated with production
					// enum-modifier: internal

					s += m_internal.Emit (depth - 1);
				break;
				case production_kind.g_enum_modifier_5:
					// emit syntax tree node associated with production
					// enum-modifier: private

					s += m_private.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule enum-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "enum_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_enum_modifier_1:
					// emit syntax tree node associated with production
					// enum-modifier: new

					s += "new";
				break;
				case production_kind.g_enum_modifier_2:
					// emit syntax tree node associated with production
					// enum-modifier: public

					s += "public";
				break;
				case production_kind.g_enum_modifier_3:
					// emit syntax tree node associated with production
					// enum-modifier: protected

					s += "protected";
				break;
				case production_kind.g_enum_modifier_4:
					// emit syntax tree node associated with production
					// enum-modifier: internal

					s += "internal";
				break;
				case production_kind.g_enum_modifier_5:
					// emit syntax tree node associated with production
					// enum-modifier: private

					s += "private";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule enum-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule enum-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			enum_modifier.production_kind kind = (enum_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case enum_modifier.production_kind.g_enum_modifier_1:
					// traverse syntax tree node associated with production
					// enum-modifier: new

						m_new.Visit (visitor, appData);
				break;
				case enum_modifier.production_kind.g_enum_modifier_2:
					// traverse syntax tree node associated with production
					// enum-modifier: public

						m_public.Visit (visitor, appData);
				break;
				case enum_modifier.production_kind.g_enum_modifier_3:
					// traverse syntax tree node associated with production
					// enum-modifier: protected

						m_protected.Visit (visitor, appData);
				break;
				case enum_modifier.production_kind.g_enum_modifier_4:
					// traverse syntax tree node associated with production
					// enum-modifier: internal

						m_internal.Visit (visitor, appData);
				break;
				case enum_modifier.production_kind.g_enum_modifier_5:
					// traverse syntax tree node associated with production
					// enum-modifier: private

						m_private.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_new?.reparent (this);
			m_public?.reparent (this);
			m_protected?.reparent (this);
			m_internal?.reparent (this);
			m_private?.reparent (this);
		}

		//
		// initialize object associated with syntax rule enum-modifier
		//

		public void _init ()
		{
			m_new = null;
			m_public = null;
			m_protected = null;
			m_internal = null;
			m_private = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule enum-modifier

		// counter of all nodes associated with syntax rule enum-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule enum-modifier
		[DataMember (Name = "m_new")] public SyntaxTreeToken m_new { get; private set; }
		[DataMember (Name = "m_public")] public SyntaxTreeToken m_public { get; private set; }
		[DataMember (Name = "m_protected")] public SyntaxTreeToken m_protected { get; private set; }
		[DataMember (Name = "m_internal")] public SyntaxTreeToken m_internal { get; private set; }
		[DataMember (Name = "m_private")] public SyntaxTreeToken m_private { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule enum-modifier

		// delegate function (callback) prototype associated with syntax rule enum-modifier
		public delegate bool enum_modifier_Callback (SyntaxTreeCallbackReason reason, enum_modifier.production_kind kind, enum_modifier p_enum_modifier);

		// event associated with syntax rule enum-modifier
		public event enum_modifier_Callback enum_modifier_Event;

		// event trigger associated with syntax rule enum-modifier
		public bool Raise_enum_modifier_Event (SyntaxTreeCallbackReason reason, enum_modifier.production_kind kind, enum_modifier p_enum_modifier)
		{
			bool? status = enum_modifier_Event?.Invoke (reason, kind, p_enum_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule enum-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule enum-modifier
		//

		public void Traverse (enum_modifier p_enum_modifier)
		{
			if (p_enum_modifier.isLocked())
				return;
			p_enum_modifier.dolock();
			enum_modifier.production_kind kind = (enum_modifier.production_kind) p_enum_modifier.kind;
			p_enum_modifier.turn_reset ();
			if (Raise_enum_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_enum_modifier))
			switch (kind)
			{
				case enum_modifier.production_kind.g_enum_modifier_1:
					// traverse syntax tree node associated with production
					// enum-modifier: new

				break;
				case enum_modifier.production_kind.g_enum_modifier_2:
					// traverse syntax tree node associated with production
					// enum-modifier: public

				break;
				case enum_modifier.production_kind.g_enum_modifier_3:
					// traverse syntax tree node associated with production
					// enum-modifier: protected

				break;
				case enum_modifier.production_kind.g_enum_modifier_4:
					// traverse syntax tree node associated with production
					// enum-modifier: internal

				break;
				case enum_modifier.production_kind.g_enum_modifier_5:
					// traverse syntax tree node associated with production
					// enum-modifier: private

				break;
			}
			Raise_enum_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_enum_modifier);
			p_enum_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule enum-modifier
		//

		public void TraverseCommon (enum_modifier p_enum_modifier)
		{
			enum_modifier.production_kind kind = (enum_modifier.production_kind) p_enum_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_enum_modifier))
			switch (kind)
			{
				case enum_modifier.production_kind.g_enum_modifier_1:
					// traverse syntax tree node associated with production
					// enum-modifier: new

						TraverseCommon (p_enum_modifier.m_new);
				break;
				case enum_modifier.production_kind.g_enum_modifier_2:
					// traverse syntax tree node associated with production
					// enum-modifier: public

						TraverseCommon (p_enum_modifier.m_public);
				break;
				case enum_modifier.production_kind.g_enum_modifier_3:
					// traverse syntax tree node associated with production
					// enum-modifier: protected

						TraverseCommon (p_enum_modifier.m_protected);
				break;
				case enum_modifier.production_kind.g_enum_modifier_4:
					// traverse syntax tree node associated with production
					// enum-modifier: internal

						TraverseCommon (p_enum_modifier.m_internal);
				break;
				case enum_modifier.production_kind.g_enum_modifier_5:
					// traverse syntax tree node associated with production
					// enum-modifier: private

						TraverseCommon (p_enum_modifier.m_private);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_enum_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule enum-modifier

		//
		// create syntax tree node associated with production
		// enum-modifier: new

		//

		public enum_modifier enum_modifier_1 (SyntaxTreeToken p_token)
		{
			enum_modifier p_enum_modifier_ref = new enum_modifier(p_token, 1);
			p_token.parent = p_enum_modifier_ref;
			Raise_enum_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_modifier.production_kind.g_enum_modifier_1, p_enum_modifier_ref);
			return p_enum_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// enum-modifier: public

		//

		public enum_modifier enum_modifier_2 (SyntaxTreeToken p_token)
		{
			enum_modifier p_enum_modifier_ref = new enum_modifier(p_token, 2);
			p_token.parent = p_enum_modifier_ref;
			Raise_enum_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_modifier.production_kind.g_enum_modifier_2, p_enum_modifier_ref);
			return p_enum_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// enum-modifier: protected

		//

		public enum_modifier enum_modifier_3 (SyntaxTreeToken p_token)
		{
			enum_modifier p_enum_modifier_ref = new enum_modifier(p_token, 3);
			p_token.parent = p_enum_modifier_ref;
			Raise_enum_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_modifier.production_kind.g_enum_modifier_3, p_enum_modifier_ref);
			return p_enum_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// enum-modifier: internal

		//

		public enum_modifier enum_modifier_4 (SyntaxTreeToken p_token)
		{
			enum_modifier p_enum_modifier_ref = new enum_modifier(p_token, 4);
			p_token.parent = p_enum_modifier_ref;
			Raise_enum_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_modifier.production_kind.g_enum_modifier_4, p_enum_modifier_ref);
			return p_enum_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// enum-modifier: private

		//

		public enum_modifier enum_modifier_5 (SyntaxTreeToken p_token)
		{
			enum_modifier p_enum_modifier_ref = new enum_modifier(p_token, 5);
			p_token.parent = p_enum_modifier_ref;
			Raise_enum_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, enum_modifier.production_kind.g_enum_modifier_5, p_enum_modifier_ref);
			return p_enum_modifier_ref;
		}
		#endregion
	};
}
